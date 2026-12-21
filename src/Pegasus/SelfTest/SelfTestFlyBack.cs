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
    /// reins back, and it won't start inside the facility or in orbit. Its rider ducks under the top of the doorway, flying back
    /// and walking in by hand, and sits up again inside (0.6.17). Part of --pegasus-features.</summary>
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
            yield return WalkInPart(p, me, open ?? spot);
            yield return UnderBarPart(p, me, open ?? spot, Pegasus.Tall + 0.5f, true);
            yield return UnderBarPart(p, me, open ?? spot, Pegasus.Tall - 0.3f, false);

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
            float t0 = Time.time, deepest = -99f, far = Flat(p.transform.position - inside), ducked = 0f; int viewIn = 0;
            while (ReturnHome.Active && Time.time - t0 < FlyBackTime)
            {
                yield return new WaitForEndOfFrame();
                deepest = Mathf.Max(deepest, Pegasus.Ends.Max(e => Pegasus.Into(p.transform.position, p.Yaw, e)));
                ducked = Mathf.Max(ducked, p.Duck);
                if (ViewInWall(me)) viewIn++;
            }
            float took = Time.time - t0, off = Flat(p.transform.position - inside);
            bool timedOut = ReturnHome.Active;
            string stage = ReturnHome.Stage;
            ReturnHome.Stop();
            Note($"fly back ({where}): {far:0} m from the spot beside the lever; took {took:0.0} s; ended {off:0.00} m from it at {p.transform.position:F1}; in the ship: {p.InShipNow}; at most {deepest:0.00} m into a wall; route stage at the end: {(timedOut ? stage : "done or gave up (see the Fly back lines in the log)")}; {(ReturnHome.Hops > hops ? "it hopped the last step in through the doorway" : "it glided in without hopping")}");
            Check($"fly back ({where}): it ends in the ship within {FlyBackNear} m of the spot beside the lever, within {FlyBackTime:0} s", () =>
                timedOut ? $"still going after {FlyBackTime:0} s, {off:0.0} m away" : !p.InShipNow ? $"it stopped outside the ship, {off:0.0} m away" : off > FlyBackNear ? $"{off:0.00} m away" : null);
            Check($"fly back ({where}): it's never inside a wall on the way", () => deepest > FlyBackWall ? $"{deepest:0.00} m in" : null);
            DuckChecks($"fly back ({where})", p, ducked, viewIn);
            yield return Dismount(p, me);
        }

        // ---------------- the rider ducks (0.6.17)
        /// <summary>Whether the rider's view (their camera) is inside a wall or anything else solid.</summary>
        static bool ViewInWall(PlayerControllerB me) =>
            me.gameplayCamera != null && Physics.CheckSphere(me.gameplayCamera.transform.position, 0.08f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore);

        /// <summary>The checks for ducking through the doorway: they ducked, their view never went into anything, and at the end
        /// they're sitting up as far as the room there lets them.</summary>
        static void DuckChecks(string what, Pegasus p, float ducked, int viewIn)
        {
            float room = Pegasus.Tall + Pegasus.RoomAbove(p.transform.position), need = Pegasus.DuckFor(p.transform.position, Vector3.zero);
            Note($"{what}: the rider ducked {ducked:0.00} m at most; at the end ducking {p.Duck:0.00} m, with {room:0.00} m of room above its hooves there");
            Check($"{what}: the rider ducks under the top of the doorway", () => ducked > 0.05f ? null : "they never ducked");
            Check($"{what}: the rider's view is never inside a wall", () => viewIn == 0 ? null : $"it was for {viewIn} frames");
            Check($"{what}: the rider sits up again inside, as far as there's room", () => p.Duck <= need + 0.05f ? null : $"still ducking {p.Duck:0.00} m where {need:0.00} m is enough");
        }

        /// <summary>Away from the ship (0.6.18): a bar across its way, this high above the ground, 5 m ahead on open ground. Above
        /// its own height ("fits"), the rider ducks under it and they walk on; lower, it can't squeeze under at all.</summary>
        static IEnumerator UnderBarPart(Pegasus p, PlayerControllerB me, Vector3 from, float high, bool fits)
        {
            string what = fits ? $"a bar {high:0.0} m up (above its own height)" : $"a bar {high:0.0} m up (lower than its own body)";
            Stand(p, from); GoOutdoors(me, Beside(p, 2f));
            yield return Mount(p, me);
            var start = p.transform.position; float yaw = p.Yaw;
            var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var bar = new GameObject("Pegasus selftest bar") { layer = 0 };
            bar.transform.position = start + fwd * 5f + Vector3.up * (high + 0.15f);
            bar.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            bar.AddComponent<BoxCollider>().size = new Vector3(8f, 0.3f, 0.4f);
            Physics.SyncTransforms();
            keys = new Riding.Keys { Move = new Vector2(0f, 1f), Look = yaw };
            float t0 = Time.time, ducked = 0f, deepest = 0f, most = 0f; int viewIn = 0;
            while (Time.time - t0 < 8f && most < 9f)
            {
                yield return new WaitForEndOfFrame();
                most = Mathf.Max(most, Vector3.Dot(p.transform.position - start, fwd));
                ducked = Mathf.Max(ducked, p.Duck);
                deepest = Mathf.Max(deepest, Pegasus.Ends.Max(e => Pegasus.Into(p.transform.position, p.Yaw, e)));
                if (ViewInWall(me)) viewIn++;
            }
            keys = new Riding.Keys { Look = yaw };
            Object.Destroy(bar);
            Note($"under {what}: went {most:0.0} m (the bar is 5 m ahead); the rider ducked {ducked:0.00} m at most");
            if (fits)
            {
                Check($"under {what}: it walks on under it", () => most >= 7f ? null : $"it stopped {most:0.0} m along");
                Check($"under {what}: the rider ducks", () => ducked > 0.3f ? null : $"only {ducked:0.00} m");
                Check($"under {what}: the rider's view is never inside it", () => viewIn == 0 ? null : $"it was for {viewIn} frames");
            }
            else Check($"under {what}: it can't squeeze under", () => most < 5f - Pegasus.Radius + 0.1f ? null : $"it got {most:0.0} m along");
            Check($"under {what}: it's never inside anything", () => deepest > FlyBackWall ? $"{deepest:0.00} m in" : null);
            yield return Wait(0.3f);
            yield return Dismount(p, me);
        }

        /// <summary>Riding it in through the doorway by hand, at a walk, from 5 m out on the ground.</summary>
        static IEnumerator WalkInPart(Pegasus p, PlayerControllerB me, Vector3 from)
        {
            Stand(p, from); GoOutdoors(me, Beside(p, 2f));
            yield return Mount(p, me);
            bool began = ReturnHome.BeginForTest(me, p);
            var door = ReturnHome.Door; var axis = ReturnHome.Axis; float floor = ReturnHome.ShipFloor;
            ReturnHome.Stop();
            if (!began) { Note("walk in by hand: skipped (couldn't find the doorway)"); yield return Dismount(p, me); yield break; }
            var start = Pegasus.Ground(new Vector3(door.x, floor, door.z) + axis * 5f, 1f, 2f, out var g) ? g.point : (Vector3?)null;
            if (!start.HasValue || start.Value.y < floor - Pegasus.StepUp + 0.05f)
            {
                Note($"walk in by hand: skipped (the ground 5 m out from the doorway is {(start.HasValue ? $"{floor - start.Value.y:0.00} m below the ship's floor, too low to walk up" : "missing")})");
                yield return Dismount(p, me); yield break;
            }
            p.Place(start.Value); p.Vel = Vector3.zero; p.Air = false;
            float yaw = Mathf.Atan2(-axis.x, -axis.z) * Mathf.Rad2Deg;
            p.Turn(yaw);
            keys = new Riding.Keys { Move = new Vector2(0f, 1f), Look = yaw };
            float t0 = Time.time, ducked = 0f, deepest = 0f; int viewIn = 0;
            while (Time.time - t0 < 12f && !(p.InShipNow && Vector3.Dot(Vector3.ProjectOnPlane(p.transform.position - door, Vector3.up), axis) < -1.5f))
            {
                yield return new WaitForEndOfFrame();
                ducked = Mathf.Max(ducked, p.Duck);
                deepest = Mathf.Max(deepest, Pegasus.Ends.Max(e => Pegasus.Into(p.transform.position, p.Yaw, e)));
                if (ViewInWall(me)) viewIn++;
            }
            keys = new Riding.Keys { Look = yaw };
            yield return Wait(1f);
            float along = Vector3.Dot(Vector3.ProjectOnPlane(p.transform.position - door, Vector3.up), axis);
            Note($"walk in by hand: ended {along:0.00} m out from the doorway (less than 0 is inside) at {p.transform.position:F1} after {Time.time - t0:0.0} s");
            Check("walk in by hand: it gets into the ship through the doorway", () => p.InShipNow && along < -1f ? null : $"it stopped {along:0.00} m out from the doorway");
            Check("walk in by hand: it's never inside a wall on the way", () => deepest > FlyBackWall ? $"{deepest:0.00} m in" : null);
            DuckChecks("walk in by hand", p, ducked, viewIn);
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
