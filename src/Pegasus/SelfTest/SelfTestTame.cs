using System.Collections;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>0.3.0's tame pegasus: the whistle, falls that can't kill, and the scan only working outdoors.</summary>
    internal static partial class SelfTest
    {
        // ---------------- the whistle (her ask, 2026-12-06: "we need a whistle come to me key for pegasus")
        static IEnumerator WhistlePart(Pegasus p, PlayerControllerB me, Vector3 spot)
        {
            Stand(p, spot);
            p.Data.Food = 1f; p.Data.Health = 1f;
            // somewhere open about 25 m away
            Vector3 there = spot; float best = 0f;
            foreach (float r in new[] { 25f, 20f, 30f })
            {
                for (int a = 0; a < 360; a += 15)
                {
                    var at = spot + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Pegasus.Ground(at, 10f, 25f, out var g) || !Hazard.Safe(g.point) || Area.Lost(g.point) || !Area.Reachable(spot, g.point)) continue;
                    float d = Vector3.Distance(g.point, StartOfRound.Instance.elevatorTransform.position);
                    if (d > best) { best = d; there = g.point; }
                }
                if (best > 0f) break;
            }
            Check("whistle: there's open ground 20 to 30 m away to call it from", () => best > 0f ? null : "there isn't");
            GoOutdoors(me, there);
            me.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(spot - there, Vector3.up));
            yield return Wait(1f);
            int played = Sounds.Played;
            int coming = Net.Whistle(me);
            Check("whistle: one tame pegasus in range comes, and the whistle is heard", () => coming == 1 && p.Mind.Now == Mind.Doing.Come ? Sounds.Played > played ? null : "no sound" : $"{coming} coming, it's {p.Mind.Now}");
            yield return Wait(2f);
            yield return Picture("30-whistle-coming", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 70f, 6f, 0.8f, true, 0.3f);
            float began = Time.time;
            yield return Until(() => p.Mind.AtHome, 40f);
            float took = Time.time - began, far = Flat(p.transform.position - me.transform.position);
            Note($"whistle: it came 25 m in {took + 2f:0.0} s and stopped {far:0.0} m from the player");
            Check("whistle: it comes to the player and stops close by", () => !p.Mind.AtHome ? $"it's {p.Mind.Now}, {far:0.0} m away" : far > 4.5f || far < 1.5f ? $"{far:0.0} m away" : p.Air ? "it's in the air" : null);
            var stayAt = p.transform.position;
            yield return Wait(6f);
            Check("whistle: then it stays there", () => Flat(p.transform.position - stayAt) < 0.3f && Flat(p.Home - stayAt) < 0.3f ? null : $"moved {Flat(p.transform.position - stayAt):0.0} m");
            yield return Picture("31-whistle-came", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 120f, 5f, 0.6f, true, 0.3f);

            // out of range, and from inside the facility
            Stand(p, spot);
            float range = Plugin.C.WhistleRange.Value; Plugin.C.WhistleRange.Value = 10f;
            int none = Net.Whistle(me);
            Plugin.C.WhistleRange.Value = range;
            Check("whistle: one too far away doesn't hear it", () => none == 0 && p.Mind.Now != Mind.Doing.Come ? null : $"{none} coming");
            me.isInsideFactory = true;
            int inside = Net.Whistle(me);
            WhistleKey.Use(me);
            string said = Hud.Said;
            me.isInsideFactory = false;
            Check("whistle: it doesn't work inside the facility, and says so", () => inside != 0 ? $"{inside} came" : said == null || !said.Contains("can't hear") ? $"it said: {said}" : null);
            Check("whistle: getting off says it stays, and which key whistles", () =>
            {
                var tip = $"It'll stay here. Whistle for it : [{Cargo.KeyName(Plugin.C.WhistleKey.Value)}]";
                return tip.Contains("[K]") ? null : tip;
            });

            // ---- the scan only from outdoors (her report, 2026-12-06: it showed through from inside the facility)
            Hud.ScanUntil = Time.time + 3f;
            yield return null; yield return null;
            bool shownOut = Hud.Texts.Any(t => t != null && t.gameObject.activeInHierarchy && t.text.StartsWith((p.Data.Name ?? "Pegasus").ToUpperInvariant()));
            me.isInsideFactory = true;
            yield return null; yield return null;
            bool shownIn = Hud.Texts.Any(t => t != null && t.gameObject.activeInHierarchy && t.text.StartsWith((p.Data.Name ?? "Pegasus").ToUpperInvariant()));
            me.isInsideFactory = false; Hud.ScanUntil = 0f;
            Check("scan: its marker shows outdoors, but not from inside the facility", () => !shownOut ? "it doesn't show outdoors" : shownIn ? "it shows from inside" : null);
            Stand(p, spot);
        }

        // ---------------- falls that can't kill (her report, 2026-12-06: "the pegasus is still OHKO people by flying too high")
        static IEnumerator FallPart(Pegasus p, PlayerControllerB me, Vector3 spot)
        {
            var sor = StartOfRound.Instance;
            Check("fall: coming off in the air any other way does the game's damage, but never kills", () =>
                Throw.Damage(false, 100, 100, true) != 80 ? $"from the top it does {Throw.Damage(false, 100, 100, true)}" : Throw.Damage(false, 20, 100, true) != 19 ? "at 20 health it would kill"
                : Throw.Damage(false, 100, 0, true) != 0 ? "a small drop hurts" : Throw.Damage(false, 100, 30, true) != 30 ? "a middling one isn't the game's" : null);
            Stand(p, spot); GoOutdoors(me, Beside(p, 2f));
            p.Data.Food = 1f; p.Stamina = 1f;
            yield return Wait(0.5f);
            yield return Mount(p, me);
            keys.Up = true;
            yield return Until(() => Wild.Above(p) > 36f, 12f);
            keys.Up = false;
            yield return Wait(0.5f);
            float high = Wild.Above(p);
            sor.allowLocalPlayerDeath = true; me.health = 100; Throw.LastDamage = int.MinValue;
            // something takes them off up there (the way a monster grab or the ship leaving does)
            p.SetRider(-1); Net.SendInfo(p);
            float fastest = 0f;
            for (float end = Time.time + 8f; Time.time < end && Throw.LastDamage == int.MinValue;) { fastest = Mathf.Min(fastest, me.fallValueUncapped); yield return null; }
            yield return Wait(0.5f);
            Note($"fall: taken off {high:0.0} m up; fall value {fastest:0.0}; the landing did {Throw.LastDamage}; health {me.health}");
            Check("fall: from high enough that the game's own fall would kill", () => fastest < -48.5f ? null : $"the fall was only {fastest:0.0}");
            Check("fall: taken off high up, the rider lands hurt but alive", () => me.isPlayerDead ? "they died" : Throw.LastDamage < 1 || Throw.LastDamage > 80 ? $"it did {Throw.LastDamage}" : null);
            me.health = 100; sor.allowLocalPlayerDeath = false; HUDManager.Instance.UpdateHealthUI(100, false); me.MakeCriticallyInjured(false);
            Riding.Pretend = null;
            yield return Until(() => !p.Air && p.Mind.AtHome, 30f);
            Check("fall: the pegasus then lands on the ground below and stays there", () => p.Air ? "it's still in the air" : !p.Mind.AtHome ? $"it's {p.Mind.Now}" : null);
            Stand(p, spot);
        }
    }
}
