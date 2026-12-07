using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>--pegasus-cave: on Crystallum (a cave moon: its outdoor area is a cave inside a much bigger box, with open
    /// ground past the walls), where two players saw a pegasus stuck outside the map on 2026-12-06. Needs a profile with
    /// Crystallum (Tolian-Crystallum, in the Core essentials test profile).</summary>
    internal static partial class SelfTest
    {
        static bool Cave => HasFlag("--pegasus-cave");

        static IEnumerator CaveRun()
        {
            var sor = StartOfRound.Instance; var me = sor.localPlayerController;
            int moon = Array.FindIndex(sor.levels, l => l != null && l.PlanetName != null && l.PlanetName.IndexOf("Crystallum", StringComparison.OrdinalIgnoreCase) >= 0);
            Check("cave: find Crystallum", () => moon >= 0 ? null : "it isn't installed");
            if (moon < 0) yield break;
            yield return Land(moon);
            Check("cave: land on Crystallum", () => sor.shipHasLanded && sor.currentLevelID == moon ? null : "didn't land");
            if (!sor.shipHasLanded || sor.currentLevelID != moon) yield break;
            foreach (var e in Object.FindObjectsOfType<EnemyAI>()) if (e.IsSpawned) e.NetworkObject.Despawn(true);
            RoundManager.Instance.currentLevel.maxOutsideEnemyPowerCount = 0; RoundManager.Instance.currentLevel.maxDaytimeEnemyPowerCount = 0;
            Note($"cave: pegasi can go from {Area.Min:F0} to {Area.Max:F0}; walkable-ground checks {Area.NavChecks}");

            var spot = Area.Spot(OpenSpot());
            GoOutdoors(me, spot);
            yield return Wait(1f);
            Check("cave: the place by the ship counts as inside the map", () => Area.Lost(spot) ? Area.Why(spot) : null);

            // a tame one: getting off it, it stays right there
            var p = Net.LetOut(Store.New(), me.transform.position + me.transform.forward * 3f, 0f);
            yield return Wait(1.5f);
            Check("cave: a pegasus to test with", () => p != null ? null : "none");
            if (p == null) yield break;
            Stand(p, Area.Spot(p.transform.position));
            GoOutdoors(me, Beside(p, 2f));
            yield return Wait(0.7f);
            Net.Act("ride", p.Id);
            yield return Wait(1f);
            Check("cave: it can be ridden", () => p.RiderPlayer == me ? null : "couldn't get on");
            Net.Act("off", p.Id);
            var offAt = p.transform.position;
            yield return Wait(1.5f);
            Check("cave: once got off, its home is where it was got off, inside the map", () => Flat(p.Home - offAt) > 1f ? $"{Flat(p.Home - offAt):0.0} m away" : Area.Lost(p.Home) ? Area.Why(p.Home) : null);
            yield return Picture("50-crystallum", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 70f, 5.5f, 0.8f);

            // where it would wander to: never past the cave's walls
            {
                int bad = 0, found = 0;
                for (int i = 0; i < 600; i++)
                {
                    var at = Mind.Pick(p.Home, p.transform.position, Plugin.C.Wander.Value, out _);
                    if (!at.HasValue) continue;
                    found++;
                    if (Area.Lost(at.Value) || !Area.Reachable(p.transform.position, at.Value)) bad++;
                }
                Note($"cave: {found} of 600 tries found somewhere to wander to");
                Check("cave: it never picks somewhere players can't reach to wander to", () => found < 10 ? $"only {found} of 600 tries found somewhere" : bad > 0 ? $"{bad} of {found} can't be reached" : null);
            }

            // somewhere inside the moon's box but past the cave's walls (where it got stuck): it gets back
            Vector3? past = null; int tried = 0;
            for (float x = Area.Min.x + 5f; x < Area.Max.x - 5f && past == null; x += 8f)
                for (float z = Area.Min.z + 5f; z < Area.Max.z - 5f && past == null; z += 8f)
                {
                    var top = new Vector3(x, Area.Max.y - 1f, z);
                    if (!Physics.Raycast(top, Vector3.down, out var hit, Area.Max.y - Area.Min.y, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) continue;
                    tried++;
                    var at = hit.point + Vector3.up * 0.1f;
                    string why = Area.Why(at);
                    if (why != null && why != "outside the box" && Flat(at - spot) > 40f) past = at;
                }
            Note($"cave: looked at {tried} places in the box; {(past.HasValue ? $"one past the walls at {past.Value:F0} ({Area.Why(past.Value)})" : "none past the walls")}");
            Check("cave: there is somewhere in the moon's box players can't reach (what the 0.3.0 checks are for)", () => past.HasValue ? null : "found none, so this part proves nothing");
            if (past.HasValue)
            {
                int rescues = p.Rescues;
                p.Mind.Reset(p); p.Place(past.Value + Vector3.up * 2f); p.Vel = Vector3.zero; p.Air = true; p.Mind.ReturnAt = Time.time + 1000f;
                float put = Time.time;
                yield return Until(() => p.Rescues > rescues || !Area.Lost(p.transform.position) && p.Mind.AtHome, Area.RescueAfter + 25f);
                float took = Time.time - put;
                Note($"cave: {(p.Rescues > rescues ? "put back by the rescue" : "it went home by itself")} after {took:0.0} s, at {p.transform.position:F1}, {Flat(p.transform.position - p.Home):0.0} m from its home");
                Check("cave: one past the walls is back inside within 40 s", () => Area.Lost(p.transform.position) ? $"still at {p.transform.position:F0} ({Area.Why(p.transform.position)})" : took > 40f ? $"took {took:0} s" : null);
            }

            // a wild one wandering for two minutes never ends up past the walls
            var w = Net.LetOut(WildData(), spot + Vector3.up * 0.5f, 0f);
            yield return Wait(1f);
            int lostSamples = 0, samples = 0; float far = 0f, longest = 0f, since = -1f;
            for (float t = 0f; t < 120f; t += 0.5f)
            {
                yield return Wait(0.5f);
                if (w == null) break;
                samples++;
                far = Mathf.Max(far, Flat(w.transform.position - w.Home));
                if (Area.Lost(w.transform.position)) { lostSamples++; if (since < 0f) since = Time.time; longest = Mathf.Max(longest, Time.time - since); }
                else since = -1f;
            }
            Note($"cave: wild one, 120 s: {lostSamples} of {samples} looks outside the map (longest {longest:0.0} s), at most {far:0.0} m from its home");
            Check("cave: a wild one wandering never stays outside the map", () => w == null ? "it's gone" : longest > Area.RescueAfter + 2f ? $"outside for {longest:0} s" : Area.Lost(w.transform.position) ? "it ended outside" : null);

            yield return Leave();
            Check("cave: leave Crystallum", () => sor.inShipPhase ? null : "didn't leave");
            Check("no Pegasus errors in the log", () => errors.Count == 0 ? null : string.Join(" || ", errors));
        }

        static PegData WildData() { var d = Store.New(); d.Wild = true; return d; }
    }
}
