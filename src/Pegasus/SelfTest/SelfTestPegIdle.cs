using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>The idle moves on a real moon (Debug builds only), run with --peg-idle-test. It waits for whoever drives the
    /// game (the laptop's harness) to land on a moon, then by itself: puts a tame pegasus outdoors near the ship with nobody on
    /// it, watches it stand for 60 s through its own small camera (so the moves play even if the player is dead or elsewhere),
    /// and logs each kind of idle move as it starts. Then it checks that getting on (when the local player is alive) and
    /// walking off (the move path, no person needed) fade the moves out within 0.5 s, and takes the pegasus away again.
    /// Log lines: "PEGIDLE START &lt;kind&gt; ...", "PEGIDLE PASS|FAIL &lt;check&gt;: &lt;detail&gt;", "PEGIDLE NOTE ...", and last
    /// "PEGIDLE RESULT PASSED" or "PEGIDLE RESULT FAILED: &lt;reason&gt;". The same lines go to BepInEx/Pegasus-idle-test.txt.</summary>
    internal static class PegIdleTest
    {
        const string Flag = "--peg-idle-test", P = "PEGIDLE";
        const float Watch = 60f, MostFade = 0.5f;
        static readonly string[] Kinds = { "look around", "head shake", "ear flick", "tail swish", "leg rest", "breathing", "wing settle", "graze" };
        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-idle-test.txt");
        static readonly List<string> lines = new List<string>(), errors = new List<string>(), fails = new List<string>();
        static bool done;

        internal static void Start(MonoBehaviour runner)
        {
            if (!Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase))) return;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { }
            Application.logMessageReceived += (msg, stack, type) =>
            {
                if (done || (type != LogType.Exception && type != LogType.Error) || errors.Count >= 20) return;
                if ((msg ?? "").Contains("Pegasus") || (stack ?? "").Contains("PegasusMod."))
                    errors.Add((msg ?? "").Split('\n')[0] + " | " + (stack ?? "").Split('\n').FirstOrDefault(l => l.Contains("PegasusMod."))?.Trim());
            };
            runner.StartCoroutine(Guard(Run()));
            Log($"{P} started: waiting for a landing on a moon");
        }

        static void Log(string s) { lines.Add(s); Plugin.Log.LogInfo(s); try { File.WriteAllLines(ResultsPath, new[] { "RUNNING" }.Concat(lines)); } catch { } }
        static void Note(string s) => Log($"{P} NOTE {s}");
        static void Check(string name, Func<string> test, string passDetail = null)
        {
            string why;
            try { why = test(); } catch (Exception e) { why = e.GetBaseException().GetType().Name + ": " + e.GetBaseException().Message; }
            if (why == null) Log($"{P} PASS {name}: {passDetail ?? "ok"}");
            else { fails.Add(name); Log($"{P} FAIL {name}: {why}"); }
        }
        static void Finish(string stopped = null)
        {
            if (done) return;
            if (stopped != null) { fails.Add(stopped); Log($"{P} FAIL {stopped}"); }
            done = true;
            Log(fails.Count == 0 ? $"{P} RESULT PASSED" : $"{P} RESULT FAILED: {string.Join("; ", fails)}");
            try { File.WriteAllLines(ResultsPath, lines); } catch { }
        }

        /// <summary>Runs the steps (and any inside them), so an error in the test ends it with a result instead of hanging.</summary>
        static IEnumerator Guard(IEnumerator first)
        {
            var stack = new Stack<IEnumerator>(); stack.Push(first);
            while (stack.Count > 0 && !done)
            {
                object cur = null; bool more;
                try { more = stack.Peek().MoveNext(); if (more) cur = stack.Peek().Current; }
                catch (Exception e) { Cleanup(); Finish("no exceptions in the test itself: " + e.ToString().Replace("\r", "").Replace("\n", " | ")); yield break; }
                if (!more) { stack.Pop(); continue; }
                if (cur is IEnumerator inner) { stack.Push(inner); continue; }
                yield return cur;
            }
            Cleanup();
            Finish();
        }

        static IEnumerator Until(Func<bool> ok, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end && !ok();) yield return null;
        }

        static bool Landed(StartOfRound sor) => sor != null && sor.localPlayerController != null && sor.shipHasLanded && !sor.inShipPhase && !sor.shipIsLeaving
            && RoundManager.Instance != null && RoundManager.Instance.dungeonCompletedGenerating && sor.currentLevel != null;
        static bool Leaving => StartOfRound.Instance == null || StartOfRound.Instance.inShipPhase || StartOfRound.Instance.shipIsLeaving;

        static Pegasus peg; static int pegData = -1; static GameObject eye; static RenderTexture eyeTex;

        static void Cleanup()
        {
            Riding.Pretend = null;
            if (eye != null) { Object.Destroy(eye); eye = null; }
            if (eyeTex != null) { eyeTex.Release(); Object.Destroy(eyeTex); eyeTex = null; }
            try
            {
                // take it away again, so it doesn't end up as a figurine in the harness's save
                if (peg != null && peg.Net_ != null && peg.Net_.IsSpawned && Net.IsHost)
                {
                    if (peg.Rider >= 0) { peg.SetRider(-1); Net.SendInfo(peg); }
                    peg.Net_.Despawn(true);
                }
                if (pegData > 0) Store.All.Remove(pegData);
            }
            catch (Exception e) { Note("couldn't take the test pegasus away: " + e.Message); }
            peg = null;
        }

        /// <summary>Open, level ground outdoors near the ship, with room for a pegasus.</summary>
        static Vector3? OpenSpot(StartOfRound sor)
        {
            var ship = sor.elevatorTransform.position;
            int solid = sor.collidersAndRoomMaskAndDefault;
            for (float r = 14f; r < 60f; r += 2f)
                for (float a = 0f; a < 360f; a += 15f)
                {
                    var at = ship + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Physics.Raycast(at + Vector3.up * 8f, Vector3.down, out var hit, 20f, solid, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.97f) continue;
                    if (Physics.CheckSphere(hit.point + Vector3.up * 3.7f, 3.5f, solid, QueryTriggerInteraction.Ignore)) continue;
                    if (Pegasus.InShip(hit.point) || Area.Known && Area.Lost(hit.point) || Hazard.Body(hit.point, 0f)) continue;
                    // somewhere level a few metres on, for the walk-off check
                    var on = hit.point + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 7f;
                    if (!Physics.Raycast(on + Vector3.up * 8f, Vector3.down, out var h2, 20f, solid, QueryTriggerInteraction.Ignore) || h2.normal.y < 0.9f) continue;
                    if (Physics.Linecast(hit.point + Vector3.up * 1.5f, h2.point + Vector3.up * 1.5f, solid, QueryTriggerInteraction.Ignore)) continue;
                    return hit.point;
                }
            return null;
        }

        static IEnumerator Run()
        {
            StartOfRound sor = null;
            yield return Until(() => Landed(sor = StartOfRound.Instance), 1800f);
            if (!Landed(sor)) { Finish("landed on a moon: never did within 30 minutes"); yield break; }
            yield return new WaitForSecondsRealtime(3f);
            Note($"on {sor.currentLevel.PlanetName} ({sor.currentLevel.sceneName}), {Plugin.Name} {Plugin.Version}");
            Check("on a moon, not at the Company", () => Care.AtCompany ? "this is the Company" : null, sor.currentLevel.PlanetName);
            Check("this game is the host (only the host can put a pegasus out)", () => Net.IsHost ? null : "it's a client");
            if (fails.Count > 0) yield break;
            Plugin.C.WildSafe.ConfigFile.SaveOnConfigSet = false; // only for this run, not in the profile's settings file
            Plugin.C.WildSafe.Value = Plugin.C.WildRisky.Value = Plugin.C.WildRiskiest.Value = 0;
            Plugin.C.IdleAnimations.Value = true;

            // ---- 1. a pegasus outdoors, with nobody on it
            var spot = OpenSpot(sor);
            Check("there's open level ground outdoors near the ship", () => spot.HasValue ? null : "none found 14 to 60 m from the ship", spot?.ToString("F1"));
            if (!spot.HasValue) yield break;
            var data = Store.New(); pegData = data.Id;
            peg = Net.LetOut(data, spot.Value, Quaternion.LookRotation(sor.elevatorTransform.position - spot.Value).eulerAngles.y + 90f);
            yield return Until(() => peg != null && peg.Anim != null && peg.Idle != null, 10f);
            yield return new WaitForSecondsRealtime(1f);
            var p = peg;
            if (p != null) { p.Vel = Vector3.zero; p.Mind.ReturnAt = Time.time + 5000f; }
            Check("a pegasus is out on the moon, outside the ship, with no rider", () =>
                p == null || p.Idle == null ? "it didn't appear" : p.InShipNow ? "it's in the ship" : Care.AtCompany ? "it's at the Company" : p.Rider >= 0 ? $"rider {p.Rider}" : p.Data.Wild ? "it's wild" : null,
                p == null ? null : $"{p.Data.Name} at {p.transform.position:F1}, {Vector3.Distance(p.transform.position, sor.elevatorTransform.position):0} m from the ship");
            if (fails.Count > 0) yield break;

            // its own small camera, so the moves are played whoever (if anyone) is looking
            var main = sor.localPlayerController.gameplayCamera;
            eyeTex = new RenderTexture(160, 120, 16);
            eye = new GameObject("PegIdleTestEye");
            var cam = eye.AddComponent<Camera>();
            if (main != null) cam.CopyFrom(main);
            cam.targetTexture = eyeTex; cam.fieldOfView = 60f; cam.nearClipPlane = 0.05f; cam.enabled = true;
            void Aim() { var off = Quaternion.Euler(0f, p.Yaw + 90f, 0f) * Vector3.forward * 5f + Vector3.up * 1.2f; eye.transform.position = p.transform.position + off; eye.transform.rotation = Quaternion.LookRotation(p.transform.position + Vector3.up * 1.2f - eye.transform.position); }
            Aim();

            // ---- 2. 60 s standing idle, logging each kind as it starts
            var idle = p.Idle;
            var f = typeof(PegIdle).GetFields(BindingFlags.NonPublic | BindingFlags.Instance).ToDictionary(x => x.Name);
            float Get(string n) => f.TryGetValue(n, out var fi) ? (float)fi.GetValue(idle) : float.NaN;
            int headBone = Array.IndexOf(Model.Bones, "b:Bone.003");
            var head = headBone >= 0 ? p.Anim.Bones[headBone] : null;
            ulong id = p.Id;
            var count = Kinds.ToDictionary(k => k, k => 0);
            float begun = Time.time, upTime = 0f, total = 0f, headUpSum = 0f, headDownSum = 0f, upFrames = 0f, downFrames = 0f;
            long lookSlot = long.MinValue, legSlot = long.MinValue; int legWas = 0;
            bool shakeWas = false, wingsWas = false, grazeWas = false, breathSeen = false;
            float earsWas = Get("earsFrom"), tailWas = Get("tailFrom"), breathWas = Get("breath");
            int moved = 0;
            void Started(string kind, string detail = "")
            {
                count[kind]++;
                Log($"{P} START {kind} at {Time.time - begun:0.0} s{(detail.Length > 0 ? " (" + detail + ")" : "")}");
            }
            yield return Until(() => idle.Weight >= 1f || Leaving, 5f);
            begun = Time.time;
            while (Time.time - begun < Watch && !Leaving && p != null)
            {
                yield return new WaitForEndOfFrame(); // after PegAnim and the idle moves have posed the bones
                if (p == null) break;
                Aim();
                float dt = Time.deltaTime;
                total += dt;
                if (new Vector2(p.Vel.x, p.Vel.z).sqrMagnitude > 0.0625f || p.Air || p.Rider >= 0) moved++;
                bool on = idle.Weight > 0.5f, headOn = on && idle.HeadWeight > 0.5f;
                string clip = p.Anim.Current;
                bool grazing = clip == "graze";
                double at = PegIdle.SharedTime;
                float hy = head != null ? head.position.y - p.transform.position.y : 0f;
                if (!grazing && clip == "idle" && idle.HeadWeight >= 0.5f) { upTime += dt; headUpSum += hy * dt; upFrames += dt; }
                else if (grazing) { headDownSum += hy * dt; downFrames += dt; }

                if (grazing && !grazeWas) Started("graze");
                grazeWas = grazing;
                if (!on) continue;
                long ls = (long)Math.Floor(at / PegIdle.LookEvery);
                if (ls != lookSlot)
                {
                    lookSlot = ls;
                    if (headOn && PegIdle.Roll(id, 1, ls, 0) < PegIdle.LookChance)
                        Started("look around", $"{(PegIdle.Roll(id, 1, ls, 1) * 2f - 1f) * PegIdle.LookYaw:0} degrees round");
                }
                bool shake = PegIdle.During(id, 2, at, PegIdle.ShakeEvery, PegIdle.ShakeChance, PegIdle.ShakeFor, out _, out _);
                if (shake && !shakeWas && headOn) Started("head shake");
                shakeWas = shake;
                float ears = Get("earsFrom"); if (ears != earsWas) { earsWas = ears; Started("ear flick"); }
                float tail = Get("tailFrom"); if (tail != tailWas) { tailWas = tail; Started("tail swish"); }
                float br = Get("breath"); if (!breathSeen && br > breathWas) { breathSeen = true; Started("breathing", "every " + PegIdle.Breath + " s from now on"); }
                long gs = (long)Math.Floor(at / PegIdle.LegEvery);
                if (gs != legSlot)
                {
                    legSlot = gs;
                    float r = PegIdle.Roll(id, 3, gs, 0);
                    int leg = r > 0.3f && r < 0.65f ? 1 : r >= 0.65f ? 2 : 0;
                    if (leg != 0 && leg != legWas) Started("leg rest", leg == 1 ? "left hind" : "right hind");
                    legWas = leg;
                }
                bool wings = PegIdle.During(id, 4, at, PegIdle.WingsEvery, PegIdle.WingsChance, PegIdle.WingsFor, out _, out _);
                if (wings && !wingsWas) Started("wing settle");
                wingsWas = wings;
            }
            if (Leaving || p == null) { Finish("the 60 s idle watch: the ship left (or the pegasus went) after " + (Time.time - begun).ToString("0") + " s"); yield break; }
            var kinds = Kinds.Where(k => count[k] > 0).ToList();
            Note($"in {total:0.0} s: " + string.Join(", ", Kinds.Select(k => $"{k} x{count[k]}")) + $"; head {(upFrames > 0 ? headUpSum / upFrames : 0f):0.00} m up when up, "
                + $"{(downFrames > 0 ? headDownSum / downFrames : 0f):0.00} m while grazing; it moved on {moved} frames");
            Check("at least 3 different idle kinds played", () => kinds.Count >= 3 ? null : $"only {kinds.Count}: {string.Join(", ", kinds)}", $"{kinds.Count} of 8: {string.Join(", ", kinds)}");
            Check("head up (not grazing) for most of the time", () => upTime > total / 2f ? null : $"up {upTime:0.0} of {total:0.0} s", $"up {upTime:0.0} of {total:0.0} s ({upTime / Mathf.Max(total, 0.01f) * 100f:0}%)");
            Check("no exceptions during the idle watch", () => errors.Count == 0 ? null : string.Join(" || ", errors), "none");

            // ---- 3. getting on fades the idle out within 0.5 s (only with a live local player: the rider has to be someone)
            var me = sor.localPlayerController;
            yield return Until(() => idle.Weight >= 1f && idle.HeadWeight >= 1f || Leaving, 15f); // after any graze
            if (me != null && !me.isPlayerDead && me.isPlayerControlled && !me.isInsideFactory && !Leaving)
            {
                var was = me.transform.position; bool inElevator = me.isInElevator, inRoom = me.isInHangarShipRoom;
                Riding.Pretend = () => default;
                float w0 = idle.Weight;
                p.SetRider((int)me.playerClientId); Net.SendInfo(p);
                float t0 = Time.time;
                yield return Until(() => idle.Weight <= 0f && idle.HeadWeight <= 0f, 3f);
                float took = Time.time - t0;
                Check("getting on fades the idle out within 0.5 s", () => p.Rider < 0 ? "nobody got on" : idle.Weight > 0f || idle.HeadWeight > 0f ? $"still {idle.Weight:0.00} after 3 s" : took > MostFade ? $"took {took:0.00} s" : null,
                    $"{took:0.00} s from weight {w0:0.00}");
                Net.Act("off", p.Id);
                yield return Until(() => p.Rider == -1 && !me.disableMoveInput, 3f);
                Riding.Pretend = null;
                me.isInElevator = inElevator; me.isInHangarShipRoom = inRoom; me.isInsideFactory = false;
                me.TeleportPlayer(was); // back where the harness left them
                p.Vel = Vector3.zero; p.Mind.ReturnAt = Time.time + 5000f;
                yield return Until(() => idle.Weight >= 1f || Leaving, 5f);
            }
            else Note("getting on not checked: the local player is dead, inside or gone, and a rider has to be a real player (the walk-off check below still runs)");

            // ---- 4. the move path: walking off fades it out within 0.5 s (no person needed)
            if (Leaving) { Finish("the move check: the ship left first"); yield break; }
            var to = p.transform.position + Quaternion.Euler(0f, Quaternion.LookRotation(p.transform.position - sor.elevatorTransform.position).eulerAngles.y, 0f) * Vector3.forward * 7f;
            if (Pegasus.Ground(to, 4f, 8f, out var g)) to = g.point;
            float wm = idle.Weight;
            p.Home = to; p.Mind.GoHome(p);
            bool Moving() => new Vector2(p.Vel.x, p.Vel.z).sqrMagnitude >= 0.0625f || p.Air || p.Anim.Current != "idle" && p.Anim.Current != "graze";
            yield return Until(() => Moving() || Leaving, 8f);
            bool started = Moving();
            float m0 = Time.time;
            yield return Until(() => idle.Weight <= 0f && idle.HeadWeight <= 0f || Leaving, 3f);
            float mt = Time.time - m0;
            Check("walking off fades the idle out within 0.5 s", () => !started ? "it never started moving" : idle.Weight > 0f || idle.HeadWeight > 0f ? $"still {idle.Weight:0.00} after 3 s" : mt > MostFade ? $"took {mt:0.00} s" : null,
                $"{mt:0.00} s after it set off ({p.Anim.Current}), from weight {wm:0.00}");
            Check("no exceptions from the mod during the test", () => errors.Count == 0 ? null : string.Join(" || ", errors), "none");
        }
    }
}
