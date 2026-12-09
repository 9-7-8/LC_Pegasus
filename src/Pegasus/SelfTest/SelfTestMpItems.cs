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
    /// <summary>Two-player check of our items' parenting (5gj, 2026-12-07; Debug builds only), run with --pegasus-mp-items on both
    /// sides of a two-client LAN run that lands on a moon (lan.py run ... --mb-lan-nodie --pegasus-mp-items).
    /// The host puts a tame pegasus in the ship and one outdoors (both become figurines on the ship at take-off) and lays a
    /// saddlebag and a carrot outside. The CLIENT picks each one up, carries it into the ship and drops it there; both sides check it's on
    /// the ship. After take-off both sides check everything went with the ship, and that both take-off figurines lie on the
    /// ship on the client too (the host makes them, and parents don't reach other games); the client picks each up and
    /// drops it again. Each side counts "Only the server can reparent NetworkObjects" errors.
    /// --pegasus-keep-parent-sync leaves parent syncing on (before 5gj). Results: BepInEx/Pegasus-mp-items.txt on each side.</summary>
    internal static class MpItemsTest
    {
        const string Flag = "--pegasus-mp-items";
        static bool Requested => Environment.GetCommandLineArgs().Any(a => a.Equals(Flag, StringComparison.OrdinalIgnoreCase));
        static string ResultsPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-mp-items.txt");
        static readonly List<string> lines = new List<string>();
        static int passed, failed, reparentErrors;

        internal static void Start(MonoBehaviour runner)
        {
            if (!Requested) return;
            try { File.WriteAllText(ResultsPath, $"RUNNING {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n"); } catch { }
            Application.logMessageReceived += (msg, stack, type) => { if (msg != null && msg.Contains("Only the server can reparent")) reparentErrors++; };
            runner.StartCoroutine(Run());
            bool keep = Environment.GetCommandLineArgs().Any(a => a.Equals("--pegasus-keep-parent-sync", StringComparison.OrdinalIgnoreCase));
            Plugin.Log.LogInfo("[MPITEMS] started" + (keep ? " (parent sync left ON: before 5gj)" : ""));
        }

        static void Add(string s) { lines.Add(s); Plugin.Log.LogInfo("[MPITEMS] " + s); }
        static void Check(string name, Func<string> test)
        {
            string why;
            try { why = test(); } catch (Exception e) { why = e.GetType().Name + ": " + e.Message; }
            if (why == null) { passed++; Add("PASS  " + name); } else { failed++; Add($"FAIL  {name}: {why}"); }
        }
        static void Write(string status)
        {
            var head = $"{status} {DateTime.Now:yyyy-MM-dd HH:mm:ss}  side={(Net.IsHost ? "host" : "client")}  passed={passed} failed={failed}  reparent_errors={reparentErrors}";
            try { File.WriteAllText(ResultsPath, head + "\n" + string.Join("\n", lines) + "\n"); } catch { }
            Plugin.Log.LogInfo("[MPITEMS] " + head);
        }
        static IEnumerator Until(Func<bool> ok, float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end && !ok();) yield return null;
        }

        static Vector3 RowStart(StartOfRound sor)
        {
            var ship = sor.elevatorTransform.position;
            var nodes = RoundManager.Instance.outsideAINodes.Where(n => n != null).Select(n => n.transform.position).ToList();
            var best = nodes.Where(p => Vector3.Distance(p, ship) > 10f).OrderBy(p => Mathf.Abs(Vector3.Distance(p, ship) - 15f)).FirstOrDefault();
            return best == default ? ship + sor.elevatorTransform.forward * 15f : best;
        }
        static Vector3 Spot(StartOfRound sor, int i)
        {
            var start = RowStart(sor);
            var away = start - sor.elevatorTransform.position; away.y = 0f; // the row runs away from the ship, so every spot is outdoors
            var at = start + (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward) * (i * 1.3f);
            return Physics.Raycast(at + Vector3.up * 4f, Vector3.down, out var hit, 12f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point : at;
        }
        static bool OnShip(GrabbableObject g, StartOfRound sor) => g != null && g.transform.parent == sor.elevatorTransform && sor.shipBounds.bounds.Contains(g.transform.position);
        static string Where(GrabbableObject g, StartOfRound sor) => g == null ? "gone" :
            $"parent {(g.transform.parent != null ? g.transform.parent.name : "none")}, in ship bounds {sor.shipBounds.bounds.Contains(g.transform.position)}, ship room {g.isInShipRoom}, held {g.isHeld}, at {g.transform.position:F1}";

        static IEnumerator Run()
        {
            StartOfRound sor = null;
            bool ready = false;
            for (float t = 0; t < 1200 && !ready; t += 0.5f)
            {
                sor = StartOfRound.Instance;
                ready = sor != null && sor.localPlayerController != null && sor.shipHasLanded && !sor.inShipPhase && RoundManager.Instance != null
                    && RoundManager.Instance.dungeonCompletedGenerating && sor.currentLevel != null && sor.currentLevel.sceneName != "CompanyBuilding"
                    && sor.allPlayerScripts.Count(p => p != null && p.isPlayerControlled) >= 2;
                yield return new WaitForSecondsRealtime(0.5f);
            }
            if (!ready) { Add("FAIL  never landed on a moon with two players"); failed++; Write("DONE"); yield break; }
            Add($"NOTE  {(Net.IsHost ? "host" : "client")} on {sor.currentLevel.PlanetName}");
            if (Net.IsHost) yield return HostSide(sor); else yield return ClientSide(sor);
            Write("DONE");
        }

        static readonly List<GrabbableObject> ours = new List<GrabbableObject>();

        // ---------------- host ----------------
        static IEnumerator HostSide(StartOfRound sor)
        {
            Plugin.C.WildSafe.ConfigFile.SaveOnConfigSet = false; // only for this run
            Plugin.C.WildSafe.Value = Plugin.C.WildRisky.Value = Plugin.C.WildRiskiest.Value = 0;
            var box = sor.shipInnerRoomBounds.bounds;
            var inside = Pegasus.Ground(new Vector3(box.center.x, box.min.y + 1f, box.center.z), 1f, 3f, out var floor) ? floor.point : box.center;
            var shipData = Store.New();
            Net.LetOut(shipData, inside, sor.elevatorTransform.eulerAngles.y);
            Add($"NOTE  host: pegasus {shipData.Id} in the ship");
            var g0 = Object.Instantiate(Saddlebag.Item.spawnPrefab, Spot(sor, 0) + Vector3.up * 0.3f, Quaternion.identity, sor.propsContainer).GetComponent<GrabbableObject>();
            g0.NetworkObject.Spawn(); ours.Add(g0);
            var g1 = Object.Instantiate(Carrot.Item.spawnPrefab, Spot(sor, 1) + Vector3.up * 0.3f, Quaternion.identity, sor.propsContainer).GetComponent<GrabbableObject>();
            g1.NetworkObject.Spawn(); ours.Add(g1);
            // a figurine on a moon wakes up as a pegasus, so the second one is a pegasus outdoors: it becomes a figurine on the
            // ship's floor at take-off (the other way figurines are made)
            var outData = Store.New();
            Net.LetOut(outData, Spot(sor, 3), 0f);
            Add($"NOTE  host: saddlebag and carrot laid out at {RowStart(sor):F0}; pegasus {outData.Id} outdoors");
            yield return Until(() => sor.inShipPhase || ours.All(g => g != null && g.isInShipRoom && !g.isHeld), 150f);
            foreach (var g in ours) Check($"host: the {g.itemProperties.itemName} the client carried in is on the ship here", () => OnShip(g, sor) && g.isInShipRoom ? null : Where(g, sor));
            yield return Until(() => sor.inShipPhase, 300f);
            yield return new WaitForSecondsRealtime(8f);
            foreach (var g in ours) Check($"host: the {g.itemProperties.itemName} went with the ship to orbit", () => OnShip(g, sor) ? null : Where(g, sor));
            foreach (var id in new[] { shipData.Id, outData.Id })
            {
                var made = Object.FindObjectsOfType<Figurine>().FirstOrDefault(f => f.Peg == id && f.IsSpawned);
                Check($"host: pegasus {id} ({(id == shipData.Id ? "in the ship" : "outdoors")}) is a figurine on the ship", () => made == null ? "no figurine" : OnShip(made, sor) ? null : Where(made, sor));
            }
            yield return new WaitForSecondsRealtime(12f); // the client picks it up and drops it again
            Check("host: no \"Only the server can reparent\" errors on this side", () => reparentErrors == 0 ? null : $"{reparentErrors}");
        }

        // ---------------- client ----------------
        static IEnumerator ClientSide(StartOfRound sor)
        {
            var row = RowStart(sor);
            var kinds = new[] { Saddlebag.Item, Carrot.Item };
            GrabbableObject Find(Item item) => Object.FindObjectsOfType<GrabbableObject>()
                .Where(g => g.itemProperties == item && g.NetworkObject != null && g.NetworkObject.IsSpawned && !g.isInShipRoom && Vector3.Distance(g.transform.position, row) < 25f)
                .OrderBy(g => Vector3.Distance(g.transform.position, row)).FirstOrDefault();
            yield return Until(() => kinds.All(i => Find(i) != null), 30f);
            yield return new WaitForSecondsRealtime(2f);
            var me = sor.localPlayerController;
            var box = sor.shipInnerRoomBounds.bounds;
            for (int i = 0; i < kinds.Length; i++)
            {
                var item = kinds[i];
                var g = Find(item);
                Check($"client: sees the host's {item.itemName}", () => g != null ? null : "not here");
                if (g == null) continue;
                ours.Add(g);
                yield return Grab(g);
                Check($"client: picked up the {item.itemName}", () => me.currentlyHeldObjectServer == g ? null : $"holding {me.currentlyHeldObjectServer?.itemProperties?.itemName ?? "nothing"}");
                if (me.currentlyHeldObjectServer != g) continue;
                me.TeleportPlayer(new Vector3(box.center.x + (i - 1) * 0.8f, box.min.y + 0.3f, box.center.z - 1.2f));
                me.isInElevator = true; me.isInHangarShipRoom = true; me.isInsideFactory = false;
                yield return new WaitForSecondsRealtime(0.6f);
                me.DiscardHeldObject();
                yield return new WaitForSecondsRealtime(1.2f);
                Check($"client: the {item.itemName} dropped in the ship is on the ship", () => OnShip(g, sor) && g.isInShipRoom && !g.isHeld ? null : Where(g, sor));
            }
            Add($"NOTE  client: {reparentErrors} reparent errors while carrying");
            yield return Until(() => sor.inShipPhase, 300f);
            yield return new WaitForSecondsRealtime(3f);
            foreach (var g in ours) Check($"client: the {g.itemProperties.itemName} went with the ship to orbit", () => OnShip(g, sor) ? null : Where(g, sor));
            var figs = Object.FindObjectsOfType<Figurine>().Where(f => f.IsSpawned).ToList();
            Check("client: two take-off figurines here (one from the ship, one from outdoors)", () => figs.Count == 2 ? null : $"{figs.Count}");
            foreach (var made in figs)
            {
                Check($"client: figurine {made.Peg} is on the ship here too", () => OnShip(made, sor) && made.isInShipRoom ? null : Where(made, sor));
                yield return Grab(made);
                Check($"client: picked up figurine {made.Peg}", () => me.currentlyHeldObjectServer == made ? null : "not held");
                me.DiscardHeldObject();
                yield return new WaitForSecondsRealtime(1.2f);
                Check($"client: dropped figurine {made.Peg} on the ship again", () => OnShip(made, sor) ? null : Where(made, sor));
            }
            Check("client: no \"Only the server can reparent\" errors on this side", () => reparentErrors == 0 ? null : $"{reparentErrors}");
        }

        static IEnumerator Grab(GrabbableObject g)
        {
            var me = StartOfRound.Instance.localPlayerController;
            if (me.currentlyHeldObjectServer != null && me.currentlyHeldObjectServer != g) { me.DiscardHeldObject(); yield return new WaitForSecondsRealtime(1f); }
            me.TeleportPlayer(g.transform.position + Vector3.right * 0.8f + Vector3.up * 0.1f);
            me.isInElevator = me.isInHangarShipRoom = StartOfRound.Instance.shipInnerRoomBounds.bounds.Contains(g.transform.position);
            yield return new WaitForSecondsRealtime(0.4f);
            var off = Object.FindObjectsOfType<GrabbableObject>().Where(o => o != g).SelectMany(o => o.GetComponentsInChildren<Collider>()).Where(c => c.enabled).ToList();
            foreach (var c in off) c.enabled = false;
            var cam = me.gameplayCamera.transform; var was = cam.rotation;
            var col = g.GetComponent<BoxCollider>();
            cam.rotation = Quaternion.LookRotation((col != null ? g.transform.TransformPoint(col.center) : g.transform.position) - cam.position);
            me.BeginGrabObject();
            cam.rotation = was;
            foreach (var c in off) if (c != null) c.enabled = true;
            yield return Until(() => me.currentlyHeldObjectServer == g && !me.isGrabbingObjectAnimation, 5f);
            yield return new WaitForSecondsRealtime(0.3f);
        }
    }
}
