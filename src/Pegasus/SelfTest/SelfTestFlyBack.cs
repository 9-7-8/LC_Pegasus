using System;
using System.Collections;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>The fly back key (0.6.12, ReturnHome): from about 80 m out on open ground, and again from behind a hill or rock
    /// if the moon has one, it has to end in the ship beside the lever, never in a wall, within 90 s. A move key takes the
    /// reins back, and it won't start inside the facility or in orbit. Part of --pegasus-features.</summary>
    internal static partial class SelfTest
    {
        const float FlyBackOut = 80f, FlyBackTime = 90f, FlyBackNear = 1.5f, FlyBackWall = 0.08f;
        static bool FlyBack => HasFlag("--pegasus-flyback");

        /// <summary>--pegasus-flyback (tools/selftest.sh plain flyback): only these checks, on the features test's moon.</summary>
        static IEnumerator FlyBackRun()
        {
            var sor = StartOfRound.Instance; var me = sor.localPlayerController;
            int moon = Array.FindIndex(sor.levels, l => l.sceneName == "Level2Assurance");
            if (moon < 0) moon = Array.FindIndex(sor.levels, l => l.sceneName == "Level1Experimentation");
            sor.levels[moon].currentWeather = LevelWeatherType.None;
            if (sor.currentLevelID != moon) { sor.ChangeLevelServerRpc(moon, Object.FindObjectOfType<Terminal>().groupCredits); yield return new WaitForSecondsRealtime(12f); }
            sor.StartGameServerRpc();
            yield return Until(() => sor.shipHasLanded, 150f);
            yield return Wait(5f);
            Check("fly back: land", () => sor.shipHasLanded ? null : "didn't land");
            if (failed > 0) yield break;
            foreach (var e in Object.FindObjectsOfType<EnemyAI>()) if (e.IsSpawned) e.NetworkObject.Despawn(true);
            RoundManager.Instance.currentLevel.maxOutsideEnemyPowerCount = 0; RoundManager.Instance.currentLevel.maxDaytimeEnemyPowerCount = 0;
            var spot = OpenSpot();
            GoOutdoors(me, spot);
            yield return Wait(1f);
            var d0 = Store.New();
            Figurine.Make(d0, me.transform.position + me.transform.forward * 1.2f + Vector3.up * 0.3f, 0f, sor.propsContainer, false, false, false);
            int id = d0.Id;
            yield return Until(() => Pegasus.All.Any(x => x.Data?.Id == id), 15f);
            var p = Pegasus.All.FirstOrDefault(x => x.Data?.Id == id);
            Check("fly back: a pegasus to test with", () => p != null ? null : "none");
            if (p == null) yield break;
            p.Mind.ReturnAt = Time.time + 5000f;
            yield return FlyBackPart(p, me, spot);
            Check("no Pegasus errors in the log", () => errors.Count == 0 ? null : string.Join(" || ", errors));
        }

        static IEnumerator FlyBackPart(Pegasus p, PlayerControllerB me, Vector3 spot)
        {
            var open = FlyBackSpot(false);
            var hidden = FlyBackSpot(true);
            Check("fly back: there's open ground about 80 m from the ship", () => open.HasValue ? null : "none found");
            if (open.HasValue) yield return FlyBackFrom(p, me, open.Value, "open ground");
            if (hidden.HasValue) yield return FlyBackFrom(p, me, hidden.Value, "behind a hill or rock");
            else Note("fly back: this moon has no spot about 80 m out with the ship hidden behind a hill or rock; that run is skipped");

            // a move key takes the reins back
            var from = open ?? spot;
            Stand(p, from); GoOutdoors(me, Beside(p, 2f));
            yield return Mount(p, me);
            bool started = ReturnHome.BeginForTest(me, p);
            yield return Wait(1.5f);
            bool stillOn = ReturnHome.Active;
            keys = new Riding.Keys { Move = new Vector2(0f, 1f), Look = p.Yaw };
            yield return Wait(0.3f);
            bool cancelled = !ReturnHome.Active;
            keys = default;
            ReturnHome.Stop();
            Check("fly back: a move key takes the reins back", () => !started ? "it didn't start" : !stillOn ? "it stopped by itself" : cancelled ? null : "it kept flying");
            yield return Dismount(p, me);

            // it won't start inside the facility
            Stand(p, from); GoOutdoors(me, Beside(p, 2f));
            yield return Mount(p, me);
            me.isInsideFactory = true;
            bool inFacility = ReturnHome.BeginForTest(me, p);
            me.isInsideFactory = false;
            ReturnHome.Stop();
            Check("fly back: it won't start inside the facility", () => inFacility ? "it started" : null);

            // or in orbit (the ship isn't down)
            var sor = StartOfRound.Instance;
            bool landed = sor.shipHasLanded;
            sor.shipHasLanded = false;
            bool inOrbit = ReturnHome.BeginForTest(me, p);
            sor.shipHasLanded = landed;
            ReturnHome.Stop();
            Check("fly back: it won't start in orbit", () => inOrbit ? "it started" : null);
            yield return Dismount(p, me);
            Stand(p, spot);
        }

        static IEnumerator FlyBackFrom(Pegasus p, PlayerControllerB me, Vector3 from, string where)
        {
            Stand(p, from); GoOutdoors(me, Beside(p, 2f));
            yield return Mount(p, me);
            p.Stamina = 1f;
            int hops = ReturnHome.Hops;
            bool started = ReturnHome.BeginForTest(me, p);
            Check($"fly back ({where}): it starts", () => started ? null : "it didn't");
            if (!started) { yield return Dismount(p, me); yield break; }
            var inside = ReturnHome.Inside;
            float t0 = Time.time, deepest = -99f, far = Flat(p.transform.position - inside);
            while (ReturnHome.Active && Time.time - t0 < FlyBackTime)
            {
                yield return new WaitForEndOfFrame();
                deepest = Mathf.Max(deepest, Pegasus.Ends.Max(e => Pegasus.Into(p.transform.position, p.Yaw, e)));
            }
            float took = Time.time - t0, off = Flat(p.transform.position - inside);
            bool timedOut = ReturnHome.Active;
            string stage = ReturnHome.Stage;
            ReturnHome.Stop();
            Note($"fly back ({where}): {far:0} m from the spot beside the lever; took {took:0.0} s; ended {off:0.00} m from it at {p.transform.position:F1}; in the ship: {p.InShipNow}; at most {deepest:0.00} m into a wall; route stage at the end: {(timedOut ? stage : "done or gave up (see the Fly back lines in the log)")}; {(ReturnHome.Hops > hops ? "it hopped the last step in through the doorway" : "it glided in without hopping")}");
            Check($"fly back ({where}): it ends in the ship within {FlyBackNear} m of the spot beside the lever, within {FlyBackTime:0} s", () =>
                timedOut ? $"still going after {FlyBackTime:0} s, {off:0.0} m away" : !p.InShipNow ? $"it stopped outside the ship, {off:0.0} m away" : off > FlyBackNear ? $"{off:0.00} m away" : null);
            Check($"fly back ({where}): it's never inside a wall on the way", () => deepest > FlyBackWall ? $"{deepest:0.00} m in" : null);
            yield return Dismount(p, me);
        }

        /// <summary>Open, fairly level ground about 80 m from the ship. With hidden, one where a hill or rock blocks the straight
        /// line to the ship's door (so it has to climb over it).</summary>
        static Vector3? FlyBackSpot(bool hidden)
        {
            var sor = StartOfRound.Instance;
            var ship = sor.elevatorTransform.position;
            var door = sor.shipDoorNode != null ? sor.shipDoorNode.position : ship;
            int solid = sor.collidersAndRoomMaskAndDefault;
            for (float r = FlyBackOut - 10f; r <= FlyBackOut + 10f; r += 5f)
                for (float a = 0f; a < 360f; a += 10f)
                {
                    var at = ship + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Physics.Raycast(at + Vector3.up * 60f, Vector3.down, out var hit, 150f, solid, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.9f) continue;
                    if (Physics.CheckSphere(hit.point + Vector3.up * 3.7f, 3.5f, solid, QueryTriggerInteraction.Ignore)) continue;
                    // open sky above it, so it can take off
                    if (Physics.SphereCast(hit.point + Vector3.up * 60f, 3f, Vector3.down, out var sky, 60f, solid, QueryTriggerInteraction.Ignore) && sky.point.y > hit.point.y + 3f) continue;
                    var eye = hit.point + Vector3.up * 2f;
                    var to = door + Vector3.up * 1f - eye;
                    bool blocked = Physics.Raycast(eye, to.normalized, out var block, to.magnitude, solid, QueryTriggerInteraction.Ignore)
                        && Flat(block.point - door) > 12f; // the ship itself doesn't count
                    if (blocked == hidden) return hit.point;
                }
            return null;
        }
    }
}
