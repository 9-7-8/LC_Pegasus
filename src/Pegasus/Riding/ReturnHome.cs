using GameNetcodeStuff;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PegasusMod
{
    /// <summary>The "fly back to the ship" key (her ask, 2026-12-20 play night: "you hit it, and the pegasus automatically flies
    /// back to the ship and lands inside of it, right behind the launch (so all the way in the ship)"). On the rider's own game it
    /// presses the riding keys for them: up to a safe height, across to just outside the ship's door, down, and in through the
    /// door to beside the lever. Pressing a move, rise or sink key takes the reins back; so does pressing the key again.</summary>
    internal static class ReturnHome
    {
        enum Leg { Off, Fly, Land, Walk }
        static Leg leg = Leg.Off;
        static Pegasus who;
        static Vector3 outside, door, inside;
        static Vector3 lastPos; static float lastAt, stuckFor;
        const float Cruise = 10f;      // how far above the ground ahead it flies (m)
        const float Look = 12f;        // how far ahead it checks the ground (m)

        internal static bool Active => leg != Leg.Off;
        internal static string Tip => $"Fly back to the ship : [{Cargo.KeyName(Plugin.C.FlyBackKey.Value)}]";

        /// <summary>The local player, every frame (from Hud).</summary>
        internal static void Tick()
        {
            var me = Pegasus.Local;
            var p = Pegasus.RiddenBy(me);
            if (Active && (p == null || p != who || me == null || me.isPlayerDead)) { Stop(); return; }
            var k = Plugin.C.FlyBackKey.Value;
            if (me == null || p == null || k == Key.None || Keyboard.current == null || !Keyboard.current[k].wasPressedThisFrame || Riding.Busy(me)) return;
            if (Active) { Stop(); Hud.Say("You take the reins again"); return; }
            Begin(me, p);
        }

        static void Begin(PlayerControllerB me, Pegasus p)
        {
            var sor = StartOfRound.Instance;
            if (sor == null || !sor.shipHasLanded || sor.inShipPhase || sor.shipIsLeaving) { Hud.Say("The ship isn't down"); return; }
            if (p.Break != Breaking.No) return;
            if (me.isInsideFactory) { Hud.Say("Not from in here"); return; }
            if (p.InShipNow) { Hud.Say("You're already in the ship"); return; }
            var lever = Object.FindObjectOfType<StartMatchLever>();
            if (sor.shipDoorNode == null || lever == null) { Hud.Say("Can't find the ship's door"); Plugin.Log.LogWarning("Fly back: no shipDoorNode or lever"); return; }
            door = sor.shipDoorNode.position;
            var l = lever.transform.position;
            var outward = Vector3.ProjectOnPlane(door - l, Vector3.up).normalized;
            // beside the lever, on the door's side of it, on the floor
            inside = Floor(l + outward * 1.6f, 3f) ?? Floor(sor.middleOfShipNode != null ? sor.middleOfShipNode.position : l, 3f) ?? l;
            door = Floor(door, 3f) ?? door;
            outside = Floor(door + outward * 5f, 20f) ?? door + outward * 5f;
            who = p; leg = p.Air || Flat(p.transform.position, outside) > 6f ? Leg.Fly : Leg.Walk;
            lastPos = p.transform.position; lastAt = Time.time; stuckFor = 0f;
            Hud.Say("Flying back to the ship");
            Plugin.Log.LogInfo($"Fly back: from {p.transform.position} to outside {outside}, door {door}, inside {inside}");
        }

        internal static void Stop() { leg = Leg.Off; who = null; }

#if DEBUG
        /// <summary>For the self-test: as if the rider had pressed the key. True if it started.</summary>
        internal static bool BeginForTest(PlayerControllerB me, Pegasus p) { if (!Active) Begin(me, p); return Active; }
        /// <summary>For the self-test: the spot beside the lever it walks to.</summary>
        internal static Vector3 Inside => inside;
#endif

        static Vector3? Floor(Vector3 at, float range) =>
            Physics.Raycast(at + Vector3.up * 1.5f, Vector3.down, out var hit, range, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point : (Vector3?)null;

        static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static float Heading(Vector3 from, Vector3 to) { var d = to - from; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

        /// <summary>The keys the rider would press now. "real" is what they are pressing: any move, rise or sink takes over.</summary>
        internal static Riding.Keys Keys(Pegasus p, Riding.Keys real)
        {
            if (real.Move.sqrMagnitude > 0.04f || real.Up || real.Down) { Stop(); Hud.Say("You take the reins again"); return real; }
            var sor = StartOfRound.Instance;
            if (sor == null || sor.shipIsLeaving || !sor.shipHasLanded) { Stop(); return real; }
            var pos = p.transform.position;
            var k = new Riding.Keys { Look = real.Look };

            // stuck: no progress for a while
            if (Time.time - lastAt > 1f)
            {
                stuckFor = Vector3.Distance(pos, lastPos) < 0.4f ? stuckFor + (Time.time - lastAt) : 0f;
                lastPos = pos; lastAt = Time.time;
                if (stuckFor > 6f) { Stop(); Hud.Say("Your pegasus can't find a way back from here"); return real; }
            }

            switch (leg)
            {
                case Leg.Fly:
                {
                    float d = Flat(pos, outside);
                    if (d < 3f) { leg = Leg.Land; break; }
                    k.Look = Heading(pos, outside); k.Move = new Vector2(0f, Mathf.Clamp01(d / 6f) * 0.8f + 0.2f);
                    // the height to keep: above the ground below and ahead, and above the ship's door as it gets close
                    float ground = pos.y - 50f;
                    var fwd = Quaternion.Euler(0f, k.Look, 0f) * Vector3.forward;
                    foreach (float ahead in new[] { 0f, Look * 0.5f, Look })
                    {
                        var g = Floor(pos + fwd * ahead + Vector3.up * 60f, 200f);
                        if (g.HasValue) ground = Mathf.Max(ground, g.Value.y);
                    }
                    float want = Mathf.Max(ground + Cruise, d < 25f ? outside.y + 4f : float.MinValue);
                    bool blocked = Physics.SphereCast(pos + Vector3.up * 1.5f, 1f, fwd, out _, 6f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore);
                    if (!p.Air && p.Stamina <= 0.15f) { } // too tired to take off: it walks that way until it can
                    else if (!p.Air) { k.Up = true; k.Move = Vector2.zero; } // take off first
                    else if (blocked || pos.y < want - 1.5f) { k.Up = true; if (blocked) k.Move *= 0.2f; }
                    else if (pos.y > want + 4f) k.Down = true;
                    break;
                }
                case Leg.Land:
                {
                    float d = Flat(pos, outside);
                    if (!p.Air) { leg = Leg.Walk; break; }
                    if (d > 2f) { k.Look = Heading(pos, outside); k.Move = new Vector2(0f, 0.35f); }
                    k.Down = true;
                    break;
                }
                case Leg.Walk:
                {
                    if (p.Air) { k.Down = true; break; }
                    // to the door first unless it's already past it, then to beside the lever
                    var to = p.InShipNow || Flat(pos, door) < 1.5f ? inside : door;
                    float d = Flat(pos, to);
                    if (to == inside && d < 0.8f)
                    {
                        Stop(); Hud.Say("Home: you're in the ship");
                        Plugin.Log.LogInfo($"Fly back: arrived at {pos}");
                        return new Riding.Keys { Look = real.Look };
                    }
                    k.Look = Heading(pos, to); k.Move = new Vector2(0f, Mathf.Clamp(d / 3f, 0.3f, 0.7f));
                    break;
                }
            }
            return k;
        }
    }
}
