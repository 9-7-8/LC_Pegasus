using Unity.Netcode;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>What a pegasus does while it stands still with nobody on it (0.6.3, the owner's ask after a play night: it
    /// shouldn't just stand there with its head down). Bones are turned after the clip has been played (PegAnim.LateUpdate
    /// calls Apply), on top of the "idle" clip, so it blends in and out with nothing else to undo:
    /// - its head held up, looking around now and then; now and then a head shake
    /// - ear flicks and tail flicks, and breathing (its belly)
    /// - resting one hind leg, then the other
    /// - now and then a short graze ("graze" clip), more often when it's hungry; never in the ship or at the Company
    /// - now and then it settles its wings: lifts them a little, shivers them and folds them again
    /// The occasional moves (looking, head shakes, resting a leg, grazing, the wings) come from its NetworkObjectId and the
    /// game's shared network clock, so every player who has them on sees the same moves at about the same time, with nothing
    /// sent. Breathing and the ear and tail flicks are each game's own. The setting Looks / IdleAnimations turns it all off.
    /// The numbers are a first guess, meant to be tuned by eye.</summary>
    internal class PegIdle
    {
        // ---------------- the numbers ----------------
        internal const float FadeIn = 1f, FadeOut = 0.25f;           // s: when it stops, and when someone gets on (or it moves)
        internal const float NeckUp = 6f, NeckUp2 = 8f, HeadDown = 8f; // degrees: the two neck bones lift, the head tips back down a little
        internal const float LookEvery = 3.5f, LookChance = 0.6f, LookYaw = 40f, LookUp = 8f, LookDown = 6f;
        internal const float ShakeEvery = 17f, ShakeChance = 0.35f, ShakeFor = 1f, ShakeRoll = 12f;
        internal const float WingsEvery = 23f, WingsChance = 0.4f, WingsFor = 1.6f, WingsLift = 7f;
        internal const float LegEvery = 14f;                          // each time, it rests the left, the right or neither hind leg
        internal const float GrazeEvery = 45f, GrazeChance = 0.5f, GrazeChanceHungry = 0.9f, GrazeAtLeast = 6f, GrazeAtMost = 10f;
        internal const float Breath = 4.2f, BellyGrows = 0.025f;       // s for one breath; how much bigger its belly gets
        internal const float EarsAtLeast = 2f, EarsAtMost = 7f, EarsFor = 0.35f, EarsTurn = 16f;
        internal const float TailAtLeast = 4f, TailAtMost = 11f, TailFor = 0.8f, TailSwing = 18f;

        // bones, found by name once (-1 if the model doesn't have one: that part is skipped)
        static int neck1 = -2, neck2, head, ears, belly, wingL, wingR, wingTipL, wingTipR;
        static int[] tail, hindL, hindR;
        static void FindBones()
        {
            if (neck1 != -2) return;
            int B(string n) => System.Array.IndexOf(Model.Bones, n);
            neck1 = B("b:Bone.002"); neck2 = B("b:Bone.013"); head = B("b:Bone.003"); ears = B("b:Bone.004"); belly = B("b:Bone.012");
            tail = new[] { B("b:Bone.006"), B("b:Bone.007"), B("b:Bone.008"), B("b:Bone.009") };
            hindL = new[] { B("b:Bone.020"), B("b:Bone.021") }; hindR = new[] { B("b:Bone.027"), B("b:Bone.028") };
            wingL = B("w:Bone.002"); wingR = B("w:Bone.018"); wingTipL = B("w:Bone.003"); wingTipR = B("w:Bone.019");
        }

        readonly Pegasus p;
        internal float Weight { get; private set; }     // 0 to 1: how much of it is on
        internal float HeadWeight { get; private set; } // the head moves: off while it grazes
        float yaw, pitch, restL, restR, breath, earsAt, earsFrom = -10f, tailAt, tailFrom = -10f, tailSide = 1f;

        internal PegIdle(Pegasus p)
        {
            this.p = p; FindBones();
            breath = Random.value * 10f; earsAt = Time.time + Random.Range(EarsAtLeast, EarsAtMost); tailAt = Time.time + Random.Range(TailAtLeast, TailAtMost);
        }

        // ---------------- the shared plan ----------------
        /// <summary>The game's network clock, which every player shares (the host's own time; clients' estimate of it).</summary>
        internal static double SharedTime
        {
            get
            {
                var nm = NetworkManager.Singleton;
                return nm != null && nm.IsListening ? nm.ServerTime.Time : Time.timeAsDouble;
            }
        }

        /// <summary>A number from 0 to 1 that's the same on every game for this pegasus, move, time slot and draw.</summary>
        internal static float Roll(ulong id, int move, long slot, int draw)
        {
            ulong x = id * 0x9E3779B97F4A7C15UL ^ (ulong)move * 0xBF58476D1CE4E5B9UL ^ (ulong)slot * 0x94D049BB133111EBUL ^ (ulong)draw * 0xD6E8FEB86659FD93UL;
            x ^= x >> 30; x *= 0xBF58476D1CE4E5B9UL; x ^= x >> 27; x *= 0x94D049BB133111EBUL; x ^= x >> 31;
            return (x >> 40) / (float)(1UL << 24);
        }

        /// <summary>Whether a move that happens at most once every "every" seconds is going on at this time; u is how far
        /// through it is (0 to 1). Each slot of time has one chance of it, starting somewhere in the slot.</summary>
        internal static bool During(ulong id, int move, double at, float every, float chance, float seconds, out float u, out long slot)
        {
            slot = (long)System.Math.Floor(at / every); u = 0f;
            if (Roll(id, move, slot, 0) >= chance) return false;
            double start = slot * (double)every + Roll(id, move, slot, 1) * System.Math.Max(0f, every - seconds);
            double into = at - start;
            if (into < 0 || into >= seconds) return false;
            u = (float)(into / seconds); return true;
        }

        /// <summary>How long this slot's graze lasts.</summary>
        static float GrazeFor(ulong id, long slot) => Mathf.Lerp(GrazeAtLeast, GrazeAtMost, Roll(id, 5, slot, 2));

        /// <summary>Whether it's grazing for a while now (the shared plan). Only where there's grass: on the ground, not in the
        /// ship, not at the Company.</summary>
        internal static bool GrazesAt(ulong id, double at, bool hungry)
        {
            long slot = (long)System.Math.Floor(at / GrazeEvery);
            return During(id, 5, at, GrazeEvery, hungry ? GrazeChanceHungry : GrazeChance, GrazeFor(id, slot), out _, out _);
        }

        internal bool Grazes =>
            Plugin.C.IdleAnimations.Value && p.Rider < 0 && !p.Air && !p.Dead && !p.Dying && !p.InShipNow && !Care.AtCompany
            && GrazesAt(p.Id, SharedTime, p.Data != null && p.Data.Food < Mind.FedEnough);

        // ---------------- every frame ----------------
        /// <summary>Turns the bones, after PegAnim has played its clips. If nobody can see it, only its weights change.</summary>
        internal void Apply(PegAnim a, float dt, bool seen)
        {
            string clip = a.Current;
            bool on = Plugin.C.IdleAnimations.Value && p.Rider < 0 && !p.Air && !p.Dead && !p.Dying && p.Break == Breaking.No
                      && (clip == "idle" || clip == "graze") && new Vector2(p.Vel.x, p.Vel.z).sqrMagnitude < 0.0625f;
            Weight = Mathf.MoveTowards(Weight, on ? 1f : 0f, dt / (on ? FadeIn : FadeOut));
            HeadWeight = Mathf.MoveTowards(HeadWeight, on && clip == "idle" ? 1f : 0f, dt / (on ? FadeIn : FadeOut));
            if (Weight <= 0f || !seen) return;
            var bones = a.Bones; var root = a.transform;
            Vector3 up = root.up, right = root.right, fwd = root.forward;
            float w = Weight, hw = Weight * HeadWeight;
            double at = SharedTime; ulong id = p.Id;

            // looking around: a new place (or straight ahead) each slot, turned to smoothly
            long lookSlot = (long)System.Math.Floor(at / LookEvery);
            float wantYaw = 0f, wantPitch = 0f;
            if (Roll(id, 1, lookSlot, 0) < LookChance)
            {
                wantYaw = (Roll(id, 1, lookSlot, 1) * 2f - 1f) * LookYaw;
                wantPitch = Mathf.Lerp(-LookUp, LookDown, Roll(id, 1, lookSlot, 2));
            }
            float k = 1f - Mathf.Exp(-3f * dt);
            yaw = Mathf.Lerp(yaw, wantYaw, k); pitch = Mathf.Lerp(pitch, wantPitch, k);
            // a head shake
            float roll = During(id, 2, at, ShakeEvery, ShakeChance, ShakeFor, out float su, out _) ? ShakeRoll * Mathf.Sin(su * Mathf.PI) * Mathf.Sin(su * Mathf.PI * 7f) : 0f;
            // breathing
            breath += dt * Mathf.PI * 2f / Breath;
            float inhale = 0.5f + 0.5f * Mathf.Sin(breath);
            // the ears
            float now = Time.time;
            if (now >= earsAt) { earsFrom = now; earsAt = now + Random.Range(EarsAtLeast, EarsAtMost); }
            float ear = now - earsFrom < EarsFor ? Mathf.Sin((now - earsFrom) / EarsFor * Mathf.PI) : 0f;

            Turn(bones, neck1, Quaternion.AngleAxis(yaw * 0.3f * hw, up) * Quaternion.AngleAxis((-NeckUp + inhale * 0.7f) * hw, right) * Quaternion.AngleAxis(roll * 0.3f * hw, fwd));
            Turn(bones, neck2, Quaternion.AngleAxis(yaw * 0.35f * hw, up) * Quaternion.AngleAxis(-NeckUp2 * hw, right) * Quaternion.AngleAxis(roll * 0.3f * hw, fwd));
            var headTurn = Quaternion.AngleAxis(roll * 0.4f * hw, fwd) * Quaternion.AngleAxis(yaw * 0.35f * hw, up) * Quaternion.AngleAxis((HeadDown + pitch) * hw, right);
            Turn(bones, head, headTurn);
            Turn(bones, ears, Quaternion.AngleAxis(ear * 6f * w, fwd) * Quaternion.AngleAxis(-ear * EarsTurn * w, right) * headTurn);

            // the tail: a swish that runs down it
            if (now >= tailAt) { tailFrom = now; tailAt = now + Random.Range(TailAtLeast, TailAtMost); tailSide = Random.value < 0.5f ? -1f : 1f; }
            float tu = (now - tailFrom) / TailFor;
            if (tu < 1f)
                for (int i = 0; i < tail.Length; i++)
                {
                    int b = tail[i]; if (b < 0) continue;
                    float lag = Mathf.Clamp01(tu * 1.3f - i * 0.1f);
                    float swing = tailSide * TailSwing * (0.4f + 0.3f * i) * Mathf.Sin(lag * Mathf.PI * 2f) * (1f - lag) * w;
                    var along = i + 1 < tail.Length && tail[i + 1] >= 0 ? bones[tail[i + 1]].position - bones[b].position : bones[b].position - bones[b].parent.position;
                    var axis = Vector3.Cross(along, right);
                    if (axis.sqrMagnitude > 1e-8f) bones[b].rotation = Quaternion.AngleAxis(swing, axis) * bones[b].rotation;
                }

            // resting a hind leg: the hock forward and the hoof tipped onto its toe
            long legSlot = (long)System.Math.Floor(at / LegEvery);
            float legRoll = Roll(id, 3, legSlot, 0);
            float kl = 1f - Mathf.Exp(-1.5f * dt);
            restL = Mathf.Lerp(restL, legRoll > 0.3f && legRoll < 0.65f ? 1f : 0f, kl);
            restR = Mathf.Lerp(restR, legRoll >= 0.65f ? 1f : 0f, kl);
            Rest(bones, hindL, restL * w, right); Rest(bones, hindR, restR * w, right);

            // breathing: the belly
            if (belly >= 0) bones[belly].localScale *= 1f + BellyGrows * inhale * w;

            // the wings: lifted a little, shivered and folded again
            if (During(id, 4, at, WingsEvery, WingsChance, WingsFor, out float wu, out _))
            {
                float env = Mathf.Sin(wu * Mathf.PI);
                float lift = (WingsLift * env + 2.5f * env * Mathf.Sin(wu * WingsFor * Mathf.PI * 2f * 11f)) * w;
                Wing(bones, root, wingL, lift, fwd); Wing(bones, root, wingR, lift, fwd);
                Wing(bones, root, wingTipL, lift * 0.6f, fwd); Wing(bones, root, wingTipR, lift * 0.6f, fwd);
            }
        }

        static void Turn(Transform[] bones, int b, Quaternion by) { if (b >= 0) bones[b].rotation = by * bones[b].rotation; }

        static void Rest(Transform[] bones, int[] leg, float how, Vector3 right)
        {
            if (how < 0.001f) return;
            Turn(bones, leg[0], Quaternion.AngleAxis(-18f * how, right));
            Turn(bones, leg[1], Quaternion.AngleAxis(35f * how, right));
        }

        /// <summary>Lifts one wing away from its side (each side turns its own way).</summary>
        static void Wing(Transform[] bones, Transform root, int b, float deg, Vector3 fwd)
        {
            if (b < 0) return;
            float side = Mathf.Sign(root.InverseTransformPoint(bones[b].position).x);
            bones[b].rotation = Quaternion.AngleAxis(side * deg, fwd) * bones[b].rotation;
        }
    }
}
