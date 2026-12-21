using GameNetcodeStuff;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>Only runs when the game is started with --pegasus-selftest (tools/selftest.sh). It hosts a LAN game on a
    /// throwaway save, lands, tests the pegasus, riding, staying put and wandering, takes pictures, writes
    /// BepInEx/Pegasus-selftest.txt and quits. It can't judge how riding feels, or test other players.</summary>
    internal static partial class SelfTest
    {
        /// <summary>The throwaway save, or (with --pegasus-savefile=NAME) a copy of a real save to check how it loads.</summary>
        static string SaveName => Environment.GetCommandLineArgs().FirstOrDefault(x => x.StartsWith("--pegasus-savefile="))?.Substring("--pegasus-savefile=".Length) ?? "PegasusSelfTest";
        static bool RealSave => SaveName != "PegasusSelfTest";
        static readonly List<string> results = new List<string>(), errors = new List<string>();
        static int passed, failed;
        static bool done;
        static Riding.Keys keys;

        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-selftest.txt");
        static string Pictures => Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-pictures");

        internal static void Start(MonoBehaviour runner)
        {
            if (!Environment.GetCommandLineArgs().Contains("--pegasus-selftest")) return;
            Application.logMessageReceived += (msg, stack, type) =>
            {
                if ((type == LogType.Error || type == LogType.Exception) && errors.Count < 20 && (msg.Contains("Pegasus") || (stack ?? "").Contains("PegasusMod.")))
                    errors.Add(msg.Split('\n')[0] + " | " + (stack ?? "").Split('\n').FirstOrDefault(l => l.Contains("PegasusMod."))?.Trim());
                // the game's own item code failing on one of our items doesn't name us (2026-12-05: the figurine had no AudioSource,
                // so GrabbableObject.PlayDropSFX threw every frame). Only our items are modded in the test profile.
                else if (type == LogType.Exception && (stack ?? "").Contains("GrabbableObject.") && errors.Count < 20)
                    errors.Add(msg.Split('\n')[0] + " | " + (stack ?? "").Split('\n').FirstOrDefault()?.Trim());
            };
            File.WriteAllText(ResultsPath, "RUNNING\n");
            Directory.CreateDirectory(Pictures);
            foreach (var old in Directory.GetFiles(Pictures, "*.png")) File.Delete(old); // so an old picture can't pass for a new one
            runner.StartCoroutine(Guard(Run()));
            runner.StartCoroutine(Watchdog());
        }

        static IEnumerator Watchdog()
        {
            yield return new WaitForSecondsRealtime(WithRnd ? 1500f : 900f);
            if (!done) { Check($"finishes within {(WithRnd ? 25 : 15)} minutes", () => "still running"); Finish(); }
        }

        /// <summary>Runs the steps (and any inside them), so an error ends the test with a result instead of hanging.</summary>
        static IEnumerator Guard(IEnumerator first)
        {
            var stack = new Stack<IEnumerator>(); stack.Push(first);
            while (stack.Count > 0 && !done)
            {
                object cur = null; bool more;
                try { more = stack.Peek().MoveNext(); if (more) cur = stack.Peek().Current; }
                catch (Exception e) { Check("no errors in the test itself", () => e.ToString().Replace("\r", "").Replace("\n", " | ")); break; }
                if (!more) { stack.Pop(); continue; }
                if (cur is IEnumerator inner) { stack.Push(inner); continue; }
                yield return cur;
            }
            if (!done) Finish();
        }

        static void Check(string name, Func<string> test)
        {
            string problem;
            try { problem = test(); } catch (Exception e) { problem = e.GetBaseException().GetType().Name + ": " + e.GetBaseException().Message; }
            if (problem == null) passed++; else failed++;
            results.Add((problem == null ? "PASS  " : "FAIL  ") + name + (problem == null ? "" : "  (" + problem + ")"));
            Plugin.Log.LogInfo("[SELFTEST] " + results[results.Count - 1]);
            File.WriteAllLines(ResultsPath, new[] { "RUNNING" }.Concat(results));
        }
        static void Note(string s) { results.Add("NOTE  " + s); Plugin.Log.LogInfo("[SELFTEST] NOTE " + s); }
        static string Near(float got, float want, float within, string what) => Mathf.Abs(got - want) <= within ? null : $"{what} {got:0.00}, expected {want:0.00} (within {within:0.00})";

        static IEnumerator Until(Func<bool> ok, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end && !ok();) yield return null;
        }
        static IEnumerator Wait(float s) { yield return new WaitForSeconds(s); }

        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

        /// <summary>A picture of something from outside, from this way round it. The camera goes along with it for a second
        /// first, so the game has time to get the brightness right.</summary>
        static IEnumerator Picture(string file, Func<Vector3> target, float turn, float far, float up, bool light = false, float strength = 1f)
        {
            var main = StartOfRound.Instance.localPlayerController.gameplayCamera;
            var rt = new RenderTexture(1000, 750, 24);
            var go = new GameObject("PegasusPicture");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(main); cam.targetTexture = rt; cam.fieldOfView = 55f; cam.nearClipPlane = 0.02f;
            if (light)
            {
                // a copy of the game's own helmet light, so it works with the game's lighting
                var lamp = Object.Instantiate(StartOfRound.Instance.localPlayerController.allHelmetLights[0].gameObject, go.transform, false);
                lamp.transform.localPosition = Vector3.zero; lamp.transform.localRotation = Quaternion.identity; lamp.SetActive(true);
                var l = lamp.GetComponent<Light>(); l.enabled = true; l.range = 20f; l.spotAngle = 110f;
                // this brightness looks right from about 2.2 m, so it's dimmed when the camera is closer. It also doesn't light up the fog
                float away = Mathf.Sqrt(far * far + up * up);
                l.intensity *= Mathf.Min(1f, away / 2.2f * (away / 2.2f)) * strength;
                foreach (var part in lamp.GetComponents<Component>()) part?.GetType().GetProperty("affectsVolumetric")?.SetValue(part, false);
            }
            var offset = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * far + Vector3.up * up;
            for (float end = Time.realtimeSinceStartup + 1.2f; Time.realtimeSinceStartup < end;)
            {
                go.transform.position = target() + offset;
                go.transform.rotation = Quaternion.LookRotation(-offset);
                yield return new WaitForEndOfFrame();
            }
            var was = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
            RenderTexture.active = was;
            File.WriteAllBytes(Path.Combine(Pictures, file + ".png"), tex.EncodeToPNG());
            Object.Destroy(tex); cam.targetTexture = null; Object.Destroy(go); Object.Destroy(rt);
        }

        /// <summary>Getting off beside a steep slope, on the side that's tried first. It also puts the player on the slope to
        /// see if they slide there, because without that, staying still wouldn't prove anything.</summary>
        static IEnumerator SteepPart(Pegasus p, PlayerControllerB me)
        {
            var sor = StartOfRound.Instance;
            float limit = me.thisController.slopeLimit;
            var was = p.transform.position; float wasYaw = p.Yaw;
            bool found = false; Vector3 stand = was, steep = was; float yaw = 0f, angle = 0f, slide = 0f;
            var triedAt = new List<Vector3>();
            int slopes = 0; // how many it has tried: a player doesn't slide on every steep place
            var probe = new GameObject("PegasusProbe").transform;
            int tries = 0;
            var ship = sor.elevatorTransform.position;
            for (float r = 4f; r < 140f && !found && slopes < 8; r += 3f)
            {
                for (float a = 0f; a < 360f && !found && slopes < 8; a += Mathf.Max(4f, 200f / r))
                {
                    bool here0 = false;
                    tries++;
                    var at = was + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Physics.Raycast(at + Vector3.up * 60f, Vector3.down, out var hit, 140f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) continue;
                    if (Vector3.Angle(hit.normal, Vector3.up) > 30f || Vector3.Distance(hit.point, ship) < 14f || Area.Known && hit.point.y < Area.Min.y) continue;
                    probe.position = hit.point;
                    for (float y = 0f; y < 360f && !here0; y += 45f)
                    {
                        probe.rotation = Quaternion.Euler(0f, y, 0f);
                        var side = hit.point + Riding.Sides(probe)[0];
                        if (Physics.Linecast(hit.point + Vector3.up * 1.4f, side + Vector3.up * 1.4f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) continue;
                        if (!Pegasus.Ground(side, 1.2f, 4f, out var down)) continue;
                        side.y = down.point.y;
                        if (Physics.CheckCapsule(side + Vector3.up * 0.7f, side + Vector3.up * 2f, 0.4f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)) continue; // the old code wouldn't use it either
                        float s = Vector3.Angle(down.normal, Vector3.up);
                        if (s < limit + 3f || s > 72f || triedAt.Any(t => Vector3.Distance(t, side) < 10f)) continue;
                        // it has to stay steep for a while downhill, or they'd stop almost straight away (0.28 m on 2026-11-29)
                        var downhill = Vector3.ProjectOnPlane(Vector3.down, down.normal); downhill.y = 0f; downhill.Normalize();
                        bool keepsGoing = true;
                        for (float d = 0.5f; keepsGoing && d <= 2.5f; d += 0.5f)
                            keepsGoing = Physics.Raycast(side + downhill * d + Vector3.up * 1f, Vector3.down, out var next, 8f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                                && Vector3.Angle(next.normal, Vector3.up) > limit && next.point.y < side.y;
                        if (!keepsGoing) continue;
                        if (!Riding.Beside(probe, limit, out var good) || Riding.Steepest(good) > limit - 10f) continue; // there has to be a gentle side too
                        here0 = true; stand = hit.point; steep = side; yaw = y; angle = s;
                    }
                    if (!here0) continue;
                    // first, does this slope really make a player slide?
                    slopes++; triedAt.Add(steep);
                    me.TeleportPlayer(steep + Vector3.up * 0.1f);
                    yield return Wait(0.2f);
                    var from = me.transform.position; bool slid = false;
                    for (float end = Time.time + 1.5f; Time.time < end;) { slid |= me.isPlayerSliding; yield return null; }
                    slide = Vector3.Distance(me.transform.position, from);
                    Note($"steep: slope {slopes}, {angle:0} degrees at {steep:F1}: put straight on it, the player moved {slide:0.00} m in 1.5 s (sliding {slid})");
                    found = slide > 0.5f;
                }
                if (((int)r & 7) == 0) yield return null;
            }
            Object.Destroy(probe.gameObject);
            Check("there's a steep slope that makes a player slide, so this test means something", () => found ? null : $"none of {slopes} slopes did, in {tries} places");
            if (!found) yield break;
            Note($"steep: standing at {stand:F1}, the side it tries first slopes {angle:0} degrees (the limit is {limit:0})");

            // then get off there
            p.Place(stand); p.Vel = Vector3.zero; p.Air = false; p.Yaw = yaw; p.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Riding.Pretend = () => default;
            p.SetRider((int)me.playerClientId);
            yield return Wait(0.8f);
            var moved = Vector3.Distance(p.transform.position, stand);
            Net.Act("off", p.Id);
            yield return Until(() => p.Rider == -1 && !me.disableMoveInput, 2f);
            yield return Wait(0.2f);
            var off = me.transform.position;
            float here = Riding.Steepest(off), away = Vector3.Distance(off, p.transform.position);
            yield return Wait(1.5f);
            float then = Vector3.Distance(me.transform.position, off);
            Note($"steep: the pegasus moved {moved:0.00} m first. The rider got off on {here:0} degrees, {away:0.0} m from it, then moved {then:0.00} m");
            Check("getting off beside a steep slope: gentle ground, and no sliding", () => here > limit ? $"on {here:0} degrees" : away > 3.5f ? $"{away:0.0} m away" : then > 0.3f ? $"slid {then:0.00} m" : null);
            Riding.Pretend = null;
            p.Place(was); p.Yaw = wasYaw; p.Vel = Vector3.zero;
            p.Mind.Reset(p);
            me.TeleportPlayer(was + p.transform.right * 2f + Vector3.up * 0.3f);
            yield return Wait(1f);
        }

        static void DeleteTestSave()
        {
            var f = Path.Combine(Application.persistentDataPath, SaveName); if (File.Exists(f)) File.Delete(f);
            // Company R&D keeps its own file per save (items left at the Company, etc.). The last rnd run's one came back
            // as 3 extra items at the Company on 2026-12-06 (a bolt and two jars), so start it fresh too
            var r = Path.Combine(Application.persistentDataPath, "CompanyRnD", SaveName + ".json"); if (File.Exists(r)) File.Delete(r);
        }

        static IEnumerator Run()
        {
            // no wild ones can turn up by chance
            Plugin.C.WildSafe.ConfigFile.SaveOnConfigSet = false; // only for this run, not in the profile's settings file
            Plugin.C.WildSafe.Value = Plugin.C.WildRisky.Value = Plugin.C.WildRiskiest.Value = 0; Plugin.C.MoonCounts.Value = "";
            PreInitSceneScript pre = null;
            yield return Until(() => (pre = Object.FindObjectOfType<PreInitSceneScript>()) != null, 60f);
            if (pre == null) { Check("launch screen", () => "never appeared"); yield break; }
            yield return new WaitForSecondsRealtime(2f);
            pre.ChooseLaunchOption(false); // LAN
            MenuManager menu = null;
            yield return Until(() => (menu = Object.FindObjectOfType<MenuManager>()) != null && !menu.isInitScene && GameNetworkManager.Instance != null, 60f);
            yield return new WaitForSecondsRealtime(3f);
            int savedCredits = 0;
            if (RealSave) { keepSave = true; savedCredits = ES3.Load("GroupCredits", SaveName, 0); }
            else if (!ReloadCheck) DeleteTestSave(); // that one loads what the last launch left
            GameNetworkManager.Instance.currentSaveFileName = SaveName;
            GameNetworkManager.Instance.lobbyHostSettings = new HostSettings("Pegasus self-test", false);
            GameNetworkManager.Instance.StartHost();
            yield return Until(() => StartOfRound.Instance?.localPlayerController != null && StartOfRound.Instance.inShipPhase && TimeOfDay.Instance != null, 90f);
            var sor = StartOfRound.Instance;
            Check("in the ship as host", () => sor?.localPlayerController != null && Net.IsHost ? null : "not in the ship");
            if (sor?.localPlayerController == null) yield break;
            var me = sor.localPlayerController;
            yield return new WaitForSecondsRealtime(10f);
            sor.allowLocalPlayerDeath = false;
            if (RealSave) { yield return RealSaveRun(savedCredits); yield break; }
            if (Probe) { yield return ProbeRun(); yield break; }
            if (Reload) { yield return ReloadRun(); yield break; }
            if (Depart) { yield return DepartRun(); yield break; }
            if (Hazards) { yield return HazardRun(); yield break; }
            if (Cave) { yield return CaveRun(); yield break; }
            if (Features) { yield return FeaturesRun(); yield break; }
            if (FlyBack) { yield return FlyBackRun(); yield break; }
            Check("the old jar can't be bought, but is still in the game's item list so old saves load right", () =>
            {
                var t = Object.FindObjectOfType<Terminal>();
                var list = sor.allItemsList.itemsList;
                int jar = list.IndexOf(Jar.Item), bag = list.IndexOf(Saddlebag.Item), fig = list.IndexOf(Figurine.Item);
                // LethalLib keeps it in buyableItemsList (taking it out would shift every later item's buy number) and removes its word
                bool word = t.terminalNodes.allKeywords.Any(k => k != null && k.word != null && k.word.ToLowerInvariant().Contains("jar") && k.word.ToLowerInvariant().Contains("pegasus"));
                return word ? "the terminal still knows the word for it" : jar < 0 ? "it isn't in the item list" : !(jar < bag && jar < fig) ? $"it moved: jar {jar}, bag {bag}, figurine {fig}" : null;
            });
            Check("\"buy pegasus jar\" can't buy the old jar", () =>
            {
                var t = Object.FindObjectOfType<Terminal>();
                int at = Array.IndexOf(t.buyableItemsList, Jar.Item);
                var buy = t.terminalNodes.allKeywords.FirstOrDefault(k => k != null && k.word == "buy");
                var hit = buy?.compatibleNouns?.FirstOrDefault(c => c?.result != null && at >= 0 && c.result.buyItemIndex == at);
                if (hit != null) return $"BUY still has a word for it: \"{hit.noun?.word}\"";
                // and typed, as a player would: whatever page comes back must not be an order for it
                string before = t.screenText.text;
                t.screenText.text = before + "buy pegasus jar"; t.textAdded = "buy pegasus jar".Length;
                var node = HarmonyLib.AccessTools.Method(typeof(Terminal), "ParsePlayerSentence").Invoke(t, null) as TerminalNode;
                t.screenText.text = before; t.textAdded = 0;
                return node != null && at >= 0 && node.buyItemIndex == at ? "typing it gives the order page" : null;
            });
            Check("the store's list doesn't mention a jar", () =>
            {
                var n = ScriptableObject.CreateInstance<TerminalNode>(); n.displayPlanetInfo = -1;
                string s = Object.FindObjectOfType<Terminal>().TextPostProcess("[buyableItemsList]", n);
                return s.ToLowerInvariant().Contains("jar") ? s : null;
            });
            Check("the old jar settings are gone from the settings file", () =>
            {
                var text = File.ReadAllText(Plugin.C.WildSafe.ConfigFile.ConfigFilePath);
                return text.Contains("[Jar]") || text.Contains("WaitAtJar") ? "they're still there" : !text.Contains("FigurinesWhenLeaving") || !text.Contains("WhistleKey") ? "the new ones aren't" : null;
            });
            Check("the model loaded", () => Model.Bones.Length == 62 && Model.Clips.Count == 9 ? null : $"{Model.Bones.Length} bones, {Model.Clips.Count} clips");

            int moon = Array.FindIndex(sor.levels, l => l.sceneName == "Level1Experimentation");
            if (sor.currentLevelID != moon) { sor.ChangeLevelServerRpc(moon, Object.FindObjectOfType<Terminal>().groupCredits); yield return new WaitForSecondsRealtime(12f); }
            // A clear day, so the weather can't get in the way
            sor.currentLevel.currentWeather = LevelWeatherType.None;
            sor.StartGameServerRpc();
            yield return Until(() => sor.shipHasLanded, 150f);
            Check("land", () => sor.shipHasLanded ? null : "didn't land");
            if (!sor.shipHasLanded) yield break;
            yield return Wait(4f);
            Check("the moon's limits are known", () => Area.Known && Area.Max.x - Area.Min.x > 50f ? null : $"{Area.Min} to {Area.Max}");

            // ---- the pegasus: somewhere open outdoors
            foreach (var e in Object.FindObjectsOfType<EnemyAI>()) if (e.IsSpawned) e.NetworkObject.Despawn(true);
            RoundManager.Instance.currentLevel.maxOutsideEnemyPowerCount = 0; RoundManager.Instance.currentLevel.maxDaytimeEnemyPowerCount = 0;
            int solid = sor.collidersAndRoomMaskAndDefault;
            float Room(Vector3 p) => Enumerable.Range(0, 16).Min(i => Physics.Raycast(p + Vector3.up * 2f, Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward, out var h, 40f, solid, QueryTriggerInteraction.Ignore) ? h.distance : 40f)
                + (Physics.Raycast(p + Vector3.up * 2f, Vector3.up, 60f, solid, QueryTriggerInteraction.Ignore) ? -100f : 0f);
            var open = GameObject.FindGameObjectsWithTag("OutsideAINode").Select(g => g.transform.position).OrderByDescending(Room).First();
            Note($"testing at {open}, with {Room(open):0} m clear around it");
            me.TeleportPlayer(open);
            me.isInElevator = false; me.isInHangarShipRoom = false; me.isInsideFactory = false;
            yield return Wait(2f);
            var first = Store.New();
            int id = first.Id;
            var p = Net.LetOut(first, me.transform.position + me.transform.forward * 3f, me.transform.eulerAngles.y + 90f);
            yield return Wait(2f);
            Check("a new pegasus has a name and a coat number", () => id > 0 && !string.IsNullOrEmpty(Store.Get(id).Name) && Store.Get(id).Coat != 0 ? null : $"id {id}");
            Check("it's outdoors, and the game's searches find it", () => p == null ? "no pegasus" : Pegasus.All.Count != 1 ? $"{Pegasus.All.Count} pegasi" : p.Data.Id != id ? "a different pegasus" : null);
            if (p == null) yield break;
            Check("it stands on the ground", () => Pegasus.Ground(p.transform.position, 1f, 1f, out var h) ? p.Air ? "it's in the air" : Near(p.transform.position.y, h.point.y, 0.12f, "height") : "no ground");
            Check("its feet are at its own height, and it's as big as it should be", () =>
            {
                float low = p.Anim.Bones.Where((b, i) => Model.Bones[i] == "b:Bone.025" || Model.Bones[i] == "b:Bone.022").Min(b => b.position.y) - p.transform.position.y;
                float shoulders = p.Anim.Bones[Array.IndexOf(Model.Bones, "b:Bone.002")].position.y - p.transform.position.y;
                return low < -0.1f || low > 0.35f ? $"hoof joints at {low:0.00}" : shoulders < 1.5f || shoulders > 1.9f ? $"shoulders at {shoulders:0.00}" : null;
            });
            yield return Picture("02-idle-side", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 90f, 5f, 0.6f);
            yield return Picture("03-idle-front", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 25f, 5f, 0.6f);

            // ---- riding
            float yaw0 = Enumerable.Range(0, 24).Select(i => i * 15f).OrderByDescending(a => Physics.SphereCast(p.transform.position + Vector3.up * 2f, 1.2f, Quaternion.Euler(0f, a, 0f) * Vector3.forward, out var h, 80f, solid, QueryTriggerInteraction.Ignore) ? h.distance : 80f).First();
            Riding.Pretend = () => keys;
            keys = new Riding.Keys { Look = yaw0 };
            float health = me.health;
            Net.Act("ride", p.Id);
            yield return Wait(1f);
            Check("the wings join its body high on the shoulders", () =>
            {
                float base_ = p.Anim.Bones[Array.IndexOf(Model.Bones, "w:Bone.001")].position.y - p.transform.position.y;
                return Near(base_, 1.15f * Model.Scale, 0.12f, "height");
            });
            Check("getting on", () => p.RiderPlayer == me && Pegasus.RiddenBy(me) == p ? null : $"rider {p.Rider}");
            Check("the rider is on its back", () => Near(Vector3.Distance(me.transform.position, p.SeatAt), 0f, 0.15f, "distance"));
            Check("the rider isn't marked as seated, can use items, and can't walk", () => me.inSpecialInteractAnimation ? "marked as seated" : me.inVehicleAnimation ? "marked as in a vehicle" : !me.disableMoveInput ? "can walk" : null);
            yield return Picture("04-mounted", () => p.transform.position + Vector3.up * 1.6f, p.Yaw + 70f, 5.5f, 0.8f);

            // the back key on the ground (0.6.9): it backs away and keeps facing where the rider looks
            var backFrom = p.transform.position; float backYaw = p.Yaw;
            keys = new Riding.Keys { Look = backYaw, Move = new Vector2(0f, -1f) };
            yield return Wait(1.5f);
            float went = Vector3.Dot(p.transform.position - backFrom, Quaternion.Euler(0f, backYaw, 0f) * Vector3.forward);
            Check("the back key walks it backwards", () => went > -1f ? $"went {went:0.0} m along its facing" : Mathf.Abs(Mathf.DeltaAngle(p.Yaw, backYaw)) > 15f ? $"turned {Mathf.DeltaAngle(p.Yaw, backYaw):0}" : p.Anim.Current != "walk" ? $"plays {p.Anim.Current}" : null);
            keys = new Riding.Keys { Look = backYaw };
            yield return Wait(1f);
            p.Vel = Vector3.zero; p.Place(backFrom);

            float run = me.movementSpeed * 2.25f;
            Note($"movementSpeed {me.movementSpeed:0.00}, so a running player goes {run:0.00} m/s; carryWeight {me.carryWeight:0.00}");
            Check("with nothing carried, its top speed is a player's running speed", () => { float w = me.carryWeight; me.carryWeight = 1f; try { return Near(Riding.TopSpeed(me, 0f), run, 0.01f, "speed"); } finally { me.carryWeight = w; } });
            Check("at 105 lb it's 80%, and at 200 lb it's about 68%", () =>
            {
                float w = me.carryWeight;
                try { me.carryWeight = 2f; float a = Riding.TopSpeed(me, 0f) / run; me.carryWeight = 1f + 200f / 105f; float b = Riding.TopSpeed(me, 0f) / run; return Near(a, 0.8f, 0.001f, "105 lb") ?? Near(b, 0.677f, 0.002f, "200 lb"); }
                finally { me.carryWeight = w; }
            });

            // Turn it the clear way first, then gallop a short way
            keys.Move = Vector2.up;
            yield return Until(() => Mathf.Abs(Mathf.DeltaAngle(p.Yaw, yaw0)) < 2f, 5f);
            keys.Move = Vector2.zero;
            yield return Wait(2f);
            var from = p.transform.position;
            keys.Move = Vector2.up;
            yield return Wait(1.1f);
            float partWay = Flat(p.Vel);
            yield return Picture("05-gallop", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 80f, 6f, 0.8f);
            float galloped = Flat(p.Vel);
            Note($"gallop: {partWay:0.0} m/s after 1.1 s, {galloped:0.0} m/s later, {Flat(p.transform.position - from):0.0} m, playing {p.Anim.Current}, in the air {p.Air}");
            Check("it builds up speed gradually on the ground", () => partWay > run * 0.25f && partWay < run * 0.98f && Flat(p.transform.position - from) > 2f ? null : $"{partWay:0.0} m/s after 1.1 s, after {Flat(p.transform.position - from):0.0} m");
            keys.Move = Vector2.zero;
            bool ranOff = p.Air;
            if (ranOff) { Note("gallop: it ran off a drop and is in the air, so it lands first"); yield return Until(() => !p.Air, 8f); }
            yield return Wait(2.2f);
            Check("it stops on the ground", () => Flat(p.Vel) < 0.1f ? null : $"still going {Flat(p.Vel):0.0} m/s");

            // Flying
            float ground = p.transform.position.y, before = p.Stamina;
            keys.Up = true;
            yield return Wait(5f);
            keys.Up = false;
            Check("jump takes off and rises", () => p.Air && p.transform.position.y - ground > 6f ? null : $"in the air {p.Air}, {p.transform.position.y - ground:0.0} m up");
            Check("stamina goes down in flight", () => Near(before - p.Stamina, 5f / Plugin.C.Stamina.Value, 0.025f, "used"));
            yield return Wait(4f);
            var hoverAt = p.transform.position;
            yield return Wait(1f);
            Check("with no keys pressed it hovers in one place", () => p.Air ? Near(Vector3.Distance(hoverAt, p.transform.position), 0f, 0.05f, "drifted") : "it landed");
            Check("hovering plays the hovering animation", () => p.Anim.Current == "hover" ? null : p.Anim.Current);
            yield return Picture("06-hover", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 50f, 8f, 0.5f);

            // Fly the way with the most room from here
            float best = 0f, air = yaw0;
            for (int i = 0; i < 24; i++)
            {
                var d = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                float room = Physics.SphereCast(p.transform.position + Vector3.up * 1.5f, 2f, d, out var h, 150f, solid, QueryTriggerInteraction.Ignore) ? h.distance : 150f;
                for (float m = 10f; m < room; m += 10f) { var q = p.transform.position + d * m; if (q.x < Area.Min.x || q.x > Area.Max.x || q.z < Area.Min.z || q.z > Area.Max.z) { room = m; break; } }
                if (room > best) { best = room; air = i * 15f; }
            }
            keys.Look = air; keys.Move = Vector2.up;
            yield return Until(() => Mathf.Abs(Mathf.DeltaAngle(p.Yaw, air)) < 2f, 6f);
            yield return Until(() => Flat(p.Vel) > Riding.TopSpeed(me, 0f) * 0.97f, 4f);
            float top = Flat(p.Vel);
            Note($"flying with {best:0} m of room: {top:0.00} m/s, top speed {Riding.TopSpeed(me, 0f):0.00}");
            Check("it reaches the same top speed in the air", () => Near(top, Riding.TopSpeed(me, 0f), 0.4f, "speed"));
            yield return Picture("07-fly", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 60f, 9f, 1f);
            me.transform.rotation = Quaternion.Euler(0f, p.Yaw, 0f); me.cameraUp = 0f; me.gameplayCamera.transform.localEulerAngles = Vector3.zero;
            yield return null;
            ScreenCapture.CaptureScreenshot(Path.Combine(Pictures, "11-riders-view.png"));
            yield return Wait(0.2f);
            keys.Move = Vector2.zero;
            float speed0 = Flat(p.Vel), t0 = Time.time;
            yield return Wait(1f);
            float after1 = Flat(p.Vel);
            yield return Until(() => Flat(p.Vel) < 0.05f, 8f);
            float stopTime = Time.time - t0, expected = speed0 / run * Plugin.C.AirStop.Value;
            Note($"let go at {speed0:0.0} m/s: {after1:0.0} m/s after 1 s, stopped after {stopTime:0.00} s");
            Check("it takes a while to stop in the air", () => after1 > speed0 * 0.55f ? Near(stopTime, expected, 0.5f, "seconds") : $"down to {after1:0.0} m/s after 1 s");

            // Turning round: momentum carries it on
            keys.Move = Vector2.up;
            yield return Until(() => Flat(p.Vel) > run * 0.8f, 3f);
            var way = p.Vel.normalized;
            keys.Look = p.Yaw + 180f;
            yield return Wait(0.6f);
            Check("when it turns round, its momentum carries it on first", () => Vector3.Dot(p.Vel, way) > run * 0.3f ? null : $"going {Vector3.Dot(p.Vel, way):0.0} m/s the old way after 0.6 s");
            keys.Move = Vector2.zero;
            yield return Wait(4f);

            // Out of stamina: a safe glide down, however high it is
            p.Stamina = 0.0001f;
            float high = p.transform.position.y;
            yield return Wait(2f);
            Check("with no stamina it glides down gently", () => p.Air && p.Vel.y < -2f && p.Vel.y > -5f || !p.Air ? null : $"sinking at {-p.Vel.y:0.0} m/s");
            yield return Picture("08-glide", () => p.transform.position + Vector3.up * 1.4f, p.Yaw + 40f, 8f, 0.5f);
            yield return Until(() => !p.Air, 40f);
            Check("it lands on the ground", () => p.Air ? $"still in the air, {p.transform.position.y - ground:0.0} m up" : Pegasus.Ground(p.transform.position, 1f, 1f, out var h) ? Near(p.transform.position.y, h.point.y, 0.15f, "height") : "no ground under it");
            Check("landing doesn't hurt the rider", () => Near(me.health, health, 0.1f, "health"));
            yield return Wait(1f);

            float speed = p.Vel.magnitude;
            Net.Act("off", p.Id);
            yield return Until(() => p.Rider == -1 && !me.disableMoveInput, 2f);
            yield return Wait(0.1f);
            var offAt = me.transform.position;
            var pegAt = p.transform.position;
            float beside = Vector3.Distance(offAt, pegAt);
            Check("getting off: the rider can walk again, and is beside it", () => p.Rider != -1 ? "still the rider" : me.disableMoveInput ? "can't walk" : beside > 3.5f ? $"{beside:0.0} m away" : null);
            // The rider sometimes keeps moving after getting off (1.9 m on 2026-11-29). This shows why
            var walk = typeof(PlayerControllerB).GetField("walkForce", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            for (int n = 0; n < 14; n++)
            {
                string slope = Physics.Raycast(me.transform.position + Vector3.up * 0.5f, Vector3.down, out var under, 3f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                    ? $"{Vector3.Angle(under.normal, Vector3.up):0} degrees on {under.collider.name}, {me.transform.position.y - under.point.y:0.00} m up" : "nothing underneath";
                Note($"getting off +{0.1f + n * 0.1f:0.0} s: moved {(me.transform.position - offAt).ToString("F2")}, speed {me.thisController.velocity.magnitude:0.0}, ground {slope}, sliding {me.isPlayerSliding}, "
                    + $"grounded {me.thisController.isGrounded}, limit {me.thisController.slopeLimit:0}, walk {walk?.GetValue(me)}, external {me.externalForces.ToString("F2")} / {me.externalForceAutoFade.ToString("F2")}, "
                    + $"fall {me.fallValue:0.0}, from the pegasus {Vector3.Distance(me.transform.position, p.transform.position):0.00} m");
                yield return Wait(0.1f);
            }
            Note($"getting off: it was going {speed:0.0} m/s, put the rider {beside:0.0} m away, then moved {Vector3.Distance(p.transform.position, pegAt):0.0} m (the rider moved {Vector3.Distance(me.transform.position, offAt):0.0} m)");
            Check("getting off doesn't hurt", () => Near(me.health, health, 0.1f, "health"));
            Riding.Pretend = null;
            yield return SteepPart(p, me);

            // The ship's teleporter (or anything else that moves the player) takes them off it. Back at the open test spot first
            // (the gallop can run it off a drop, into a river valley where nothing counts as reachable)
            if (Pegasus.Ground(open + Vector3.right * 3f, 3f, 6f, out var og)) { p.Place(og.point); p.Vel = Vector3.zero; p.Air = false; }
            me.TeleportPlayer(p.transform.position + p.transform.right * 2f);
            yield return Wait(0.5f);
            p.SetRider((int)me.playerClientId);
            yield return Wait(0.5f);
            var away = me.transform.position;
            me.TeleportPlayer(open + Vector3.up * 0.2f);
            yield return Wait(0.5f);
            Check("being teleported takes the rider off", () => p.Rider != -1 ? "still the rider" : me.disableMoveInput ? "can't walk" : Vector3.Distance(me.transform.position, open) > 4f ? $"pulled back {Vector3.Distance(me.transform.position, open):0.0} m" : null);

            // ---- a tame one stays where its rider got off (her ask, 2026-12-06: "have the pegasus, once tamed, stay put wherever you get off of it")
            var home0 = p.Home;
            Note($"tame: after the teleport it's at {p.transform.position:F1}, home {p.Home:F1}, in the air {p.Air}, lost {Area.Lost(p.transform.position)} ({Area.Why(p.transform.position)}), in a hazard {Hazard.Body(p.transform.position, 0f)}, ground below {Hazard.GroundBelow(p.transform.position + Vector3.up * 0.5f, out _)}, spot near {Mind.SpotNear(p.transform.position, p.Air):F1}; the ground below: {(Physics.Raycast(p.transform.position + Vector3.up * 0.5f, Vector3.down, out var gb, 60f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? $"{gb.point:F1} lost {Area.Lost(gb.point)} ({Area.Why(gb.point)})" : "none")}");
            Note($"it was {Flat(p.transform.position - p.Home):0.0} m from its home when the test looked, after its rider was taken off");
            bool belowLost = Area.Lost(Mind.Below(p.transform.position));
            if (belowLost) Note("tame: it was got off over somewhere players can't reach, so its spot is the nearest place that's fine");
            Check("tame: its home is where its rider got off (or the nearest place players can reach)", () =>
                belowLost ? (Area.Lost(p.Home) ? "its home is somewhere players can't reach" : Flat(p.Home - p.transform.position) > Plugin.C.Wander.Value + 1f ? $"{Flat(p.Home - p.transform.position):0.0} m away" : null)
                : Flat(p.Home - p.transform.position) < 1f ? null : $"{Flat(p.Home - p.transform.position):0.0} m away");
            yield return Until(() => p.Mind.AtHome, 40f);
            var still = p.transform.position;
            yield return Wait(20f);
            Check("tame: it stays put (no wandering)", () => p.Mind.AtHome && Flat(p.transform.position - still) < 0.3f && p.Mind.Now == Mind.Doing.Wait ? null : $"moved {Flat(p.transform.position - still):0.0} m, {p.Mind.Now}, at home {p.Mind.AtHome}");
            yield return Picture("09-staying", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 80f, 5f, 0.5f);

            // ---- a wild one wanders (the same pegasus, made wild for a moment)
            p.Data.Wild = true; p.Home = home0;
            p.Mind.Reset(p);
            Check("wild: it's due back at its home in 1 to 3 minutes", () => { float s = p.Mind.ReturnAt - Time.time; return s > 50f && s <= 180f ? null : $"in {s:0} s"; });
            p.Mind.ReturnAt = Time.time + 1000f;
            float furthest = 0f, moved = 0f; var last = p.transform.position; bool flew = false, walked = false;
            var seen = new HashSet<string>();
            float began = Time.time;
            while (Time.time < began + 110f || !walked && Time.time < began + 300f)
            {
                furthest = Mathf.Max(furthest, Vector3.Distance(p.transform.position, p.Home));
                moved += Vector3.Distance(last, p.transform.position); last = p.transform.position;
                flew |= p.Air; walked |= !p.Air && Flat(p.Vel) > 0.5f; seen.Add(p.Anim.Current);
                yield return null;
            }
            Note($"{Time.time - began:0} s of wandering: {moved:0} m, at most {furthest:0.0} m from its home, flew {flew}, walked {walked}, animations {string.Join(", ", seen)}");
            Check("wild: it wanders, but never more than 40 m from its home", () => moved < 3f ? $"only moved {moved:0.0} m" : furthest > Plugin.C.Wander.Value + 0.05f ? $"{furthest:0.0} m away" : null);
            Check("wild: it walks some of the time, instead of always flying", () => walked ? null : "it never walked");
            p.Mind.ReturnAt = Time.time; int returns = p.Mind.Returns;
            yield return Until(() => p.Mind.Returns > returns, 60f);
            Check("wild: after wandering, it goes back exactly to its home", () => p.Mind.Returns > returns ? Near(Vector3.Distance(p.transform.position, home0), 0f, 0.05f, "distance") : $"still {Vector3.Distance(p.transform.position, p.Home):0.0} m away, {p.Mind.Now}");
            p.Data.Wild = false; p.Mind.Settle(p);
            Check("tame again: it settles where it is", () => Flat(p.Home - p.transform.position) < 0.5f ? null : $"{Flat(p.Home - p.transform.position):0.0} m away");

            // ---- outside the map (Crystallum, 2026-12-06: it went past a cave's walls and stayed there)
            Check("outside the map: its home counts as reachable, and past the moon's limits doesn't", () =>
                Area.Lost(home0) ? "its home counts as lost" : !Area.Lost(new Vector3(Area.Max.x + 30f, home0.y, home0.z)) ? "past the edge doesn't" : !Area.Lost(home0 + Vector3.up * (Area.Max.y - home0.y + 20f)) ? "above the height limit doesn't" : null);
            {
                int bad = 0, found = 0;
                for (int i = 0; i < 600; i++)
                {
                    var at = Mind.Pick(p.Home, p.transform.position, Plugin.C.Wander.Value, out _);
                    if (!at.HasValue) continue;
                    found++;
                    if (Area.Lost(at.Value) || !Area.Reachable(p.transform.position, at.Value)) bad++;
                }
                Check("outside the map: it never picks somewhere players can't reach to wander to", () => found < 10 ? $"only {found} of 600 tries found somewhere" : bad > 0 ? $"{bad} of {found} can't be reached" : null);
            }
            {
                var past = new Vector3(Area.Max.x + 80f, home0.y + 5f, home0.z);
                int rescues = p.Rescues;
                p.Mind.Reset(p); p.Place(past); p.Vel = Vector3.zero; p.Air = true; p.Mind.ReturnAt = Time.time + 1000f;
                bool lostThen = Area.Lost(p.transform.position);
                float put = Time.time;
                // a tame one makes its own way home (flying through if it must); the rescue is the safety net if it can't
                yield return Until(() => p.Rescues > rescues || !Area.Lost(p.transform.position) && p.Mind.AtHome, Area.RescueAfter + 25f);
                float took = Time.time - put; bool rescued = p.Rescues > rescues;
                Note($"outside the map: {(rescued ? "put back by the rescue" : "it went home by itself")}");
                Check("outside the map: a pegasus left outside it is back within 30 s (going home by itself, or the 15 s rescue), somewhere players can reach", () =>
                    !lostThen ? "the test place didn't count as outside" : Area.Lost(p.transform.position) ? $"still at {p.transform.position}" : took > 30f ? $"took {took:0} s" : null);
                Note($"put back after {took:0.0} s at {p.transform.position}, {Vector3.Distance(p.transform.position, home0):0.0} m from its home");
                p.Mind.ReturnAt = Time.time + 1000f;
            }

            // ---- the scan marker, and the view
            var side = p.transform.position + p.transform.right * 7f;
            if (Pegasus.Ground(side, 4f, 8f, out var sh)) me.TeleportPlayer(sh.point);
            yield return Wait(0.5f);
            me.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(p.transform.position - me.transform.position, Vector3.up));
            Hud.ScanUntil = Time.time + 4f;
            yield return Wait(0.6f);
            ScreenCapture.CaptureScreenshot(Path.Combine(Pictures, "10-scan-marker.png"));
            yield return Wait(1f);

            // ---- saving
            int coat = Store.Get(id).Coat; string pegName = Store.Get(id).Name;
            Store.Save(); Store.Load();
            Check("its name and coat number are saved and loaded", () => Store.All.TryGetValue(id, out var d) && d.Coat == coat && d.Name == pegName ? null : "they changed");

            // ---- an old save's jars (0.2.0 and before): paid back, and a full one becomes a figurine where it stood
            yield return MigratePart(me);

            // ---- left behind, with FigurinesWhenLeaving off
            Check("FigurinesWhenLeaving is on by default (her ask, 2026-12-06)", () => (bool)Plugin.C.Figurines.DefaultValue ? null : "it's off");
            bool wasFig = Plugin.C.Figurines.Value;
            Plugin.C.Figurines.Value = false;
            me.TeleportPlayer(sor.playerSpawnPositions[0].position);
            me.isInElevator = true; me.isInHangarShipRoom = true;
            yield return Wait(1f);
            sor.EndGameServerRpc((int)me.playerClientId);
            yield return Until(() => sor.inShipPhase, 90f);
            yield return Wait(3f);
            Plugin.C.Figurines.Value = wasFig;
            Check("with it off, a pegasus left outdoors is gone for good", () => !sor.inShipPhase ? "the ship didn't leave" : Pegasus.All.Count > 0 ? "still there" : Store.All.ContainsKey(id) ? "still in the list" : Object.FindObjectsOfType<Figurine>().Any(f => f.Peg == id) ? "it's a figurine" : null);
            if (WithRnd) yield return BenchPart();
            Check("no errors from this mod", () => errors.Count == 0 ? null : string.Join(" || ", errors));
        }

        static void Finish()
        {
            if (done) return;
            Riding.Pretend = null;
            if (!keepSave) try { DeleteTestSave(); } catch (Exception e) { results.Add("NOTE  couldn't delete the test save: " + e.Message); }
            WriteResults();
            Application.Quit();
        }

        static void WriteResults()
        {
            done = true;
            results.Insert(0, (failed == 0 && passed > 0 ? "ALL PASSED" : $"{failed} FAILED") + $": {passed} passed, {failed} failed  ({DateTime.Now:yyyy-MM-dd HH:mm:ss}, {Plugin.Name} {Plugin.Version})");
            if (errors.Count > 0) results.Add("ERRORS  " + string.Join(" || ", errors));
            File.WriteAllLines(ResultsPath, results);
        }
    }
}
