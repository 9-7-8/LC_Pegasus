using System;
using System.Collections;
using System.IO;
using System.Linq;
using GameNetcodeStuff;
using Newtonsoft.Json;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>Pegasi after a real crash, or really quitting, during a visit to the Company (with Company R&D). It takes two
    /// launches (tools/reload_test.sh): --pegasus-reload-crash or --pegasus-reload-quit sets things up, then ends the game and
    /// keeps the throwaway save. --pegasus-reload-check loads it and counts. The game keeps pegasi's details in its save, but
    /// which ones stay at the Company is only saved in orbit, so the two have to match.</summary>
    internal static partial class SelfTest
    {
        static bool HasFlag(string f) => Environment.GetCommandLineArgs().Any(a => a.Equals(f, StringComparison.OrdinalIgnoreCase));
        static bool ReloadCrash => HasFlag("--pegasus-reload-crash");
        static bool ReloadQuit => HasFlag("--pegasus-reload-quit");
        static bool ReloadCheck => HasFlag("--pegasus-reload-check");
        static bool Reload => ReloadCrash || ReloadQuit || ReloadCheck;
        static bool keepSave; // the next launch needs it

        /// <summary>What the check should find. The setup saves it in a file, because the two launches don't share anything else.</summary>
        class Expected { public int ShipId, ShipCoat, OutId, OutCoat; public string ShipName, OutName; public float X, Y, Z; }
        static string ExpectedPath => Path.Combine(BepInEx.Paths.BepInExRootPath, "Pegasus-reload.json");

        /// <summary>Every copy of this pegasus: figurines and outdoors.</summary>
        static string Copies(int id) =>
            $"{Object.FindObjectsOfType<Figurine>().Count(f => f.Peg == id && f.IsSpawned && f.isInShipRoom)} figurine in the ship, {Object.FindObjectsOfType<Figurine>().Count(f => f.Peg == id && f.IsSpawned && !f.isInShipRoom)} figurine outside, {Pegasus.All.Count(p => p != null && p.Data?.Id == id && p.InShipNow)} awake in the ship, {Pegasus.All.Count(p => p != null && p.Data?.Id == id && !p.InShipNow)} outdoors";

        static IEnumerator ReloadRun()
        {
            var sor = StartOfRound.Instance; var me = sor.localPlayerController;
            Check("Company R&D is installed too", () => Rnd("Plugin") != null ? null : "it isn't");
            int company = Array.FindIndex(sor.levels, l => l.sceneName == "CompanyBuilding");
            Check("find the Company", () => company >= 0 ? null : "no CompanyBuilding");
            if (failed > 0) yield break;
            if (ReloadCheck) { yield return ReloadChecks(company); yield break; }

            // in orbit: the first pegasus, a figurine in the ship
            Check("reload: it's a new save", () => Store.All.Count == 0 && Object.FindObjectsOfType<Figurine>().Length == 0 ? null : $"{Store.All.Count} pegasi, {Object.FindObjectsOfType<Figurine>().Length} figurines");
            if (failed > 0) yield break;
            var shipSpot = sor.elevatorTransform.position + sor.elevatorTransform.rotation * new Vector3(-1f, 0.5f, -5f);
            var sd = Store.New(); int shipId = sd.Id;
            Figurine.Make(sd, shipSpot, 0f, sor.elevatorTransform, true, true, false);
            yield return Wait(3f);

            // first visit: it wakes in the ship, and the second pegasus is left outdoors at the Company, hungry
            yield return Land(company);
            var spot = OpenSpot();
            GoOutdoors(me, spot);
            yield return Wait(2f);
            var od = Store.New(); int outId = od.Id;
            var outPeg = Net.LetOut(od, me.transform.position + me.transform.forward * 3f, 0f);
            yield return Wait(4f);
            od.Food = 0.2f;
            Check("reload: one awake in the ship, and a different one outdoors", () => shipId != outId && Copies(shipId) == "0 figurine in the ship, 0 figurine outside, 1 awake in the ship, 0 outdoors"
                && Copies(outId) == "0 figurine in the ship, 0 figurine outside, 0 awake in the ship, 1 outdoors" ? null : $"{shipId}: {Copies(shipId)}; {outId}: {Copies(outId)}");
            if (failed > 0) yield break;
            var home = outPeg.transform.position;
            var s = Store.Get(shipId); var o = Store.Get(outId);
            File.WriteAllText(ExpectedPath, JsonConvert.SerializeObject(new Expected
            {
                ShipId = shipId,
                ShipCoat = s.Coat,
                ShipName = s.Name,
                OutId = outId,
                OutCoat = o.Coat,
                OutName = o.Name,
                X = home.x,
                Y = home.y,
                Z = home.z,
            }));
            yield return Leave();
            yield return Wait(4f); // the game has saved
            Check("reload: both are in the save, the one in the ship as a figurine", () => Store.OnDisk().Contains($"\"Id\":{shipId},") && Store.OnDisk().Contains($"\"Id\":{outId},") ? Copies(shipId).StartsWith("1 figurine in the ship") ? null : Copies(shipId) : Store.OnDisk());
            var before = Store.OnDisk();

            // second visit: it's still there and has been fed (her ask, 2026-12-06: "leaving a pegasus at gordion should have them full food when you come back")
            yield return Land(company);
            yield return Until(() => Pegasus.All.Any(p => p.Data?.Id == outId) && Pegasus.All.Any(p => p.Data?.Id == shipId), 12f);
            var back = Pegasus.All.FirstOrDefault(p => p.Data?.Id == outId);
            var inShip = Pegasus.All.FirstOrDefault(p => p.Data?.Id == shipId);
            Check("company: the one left outdoors is still there, where it was left", () => back == null ? "it isn't" : Flat(back.transform.position - home) > 1f ? $"{Flat(back.transform.position - home):0.0} m away" : null);
            Check("company: and it has been fed while you were away", () => back == null ? "it isn't there" : Near(back.Data.Food, 1f, 0.01f, "food"));
            Check("reload: the other wakes in the ship", () => inShip != null && inShip.InShipNow ? null : Copies(shipId));
            if (failed > 0) yield break;
            // swap them over, which isn't saved
            back.Place(shipSpot + Vector3.down * 0.5f); back.Mind.Settle(back);
            inShip.Place(home); inShip.Mind.Settle(inShip);
            yield return Wait(2f);
            Check("reload: swapped over, with one of each", () => Copies(outId) == "0 figurine in the ship, 0 figurine outside, 1 awake in the ship, 0 outdoors" && Copies(shipId) == "0 figurine in the ship, 0 figurine outside, 0 awake in the ship, 1 outdoors"
                ? null : $"{outId}: {Copies(outId)}; {shipId}: {Copies(shipId)}");
            Check("reload: nothing has been saved since orbit", () => Store.OnDisk() == before ? null : "it has");
            if (failed > 0) yield break;

            keepSave = true;
            if (ReloadCrash)
            {
                WriteResults(); // this ends the test too, so nothing after a wait would happen: crash straight away
                System.Diagnostics.Process.GetCurrentProcess().Kill(); // a real crash: nothing gets to save or tidy up, and only this game is ended
                yield break;
            }
            GameNetworkManager.Instance.Disconnect(); // the same as choosing to leave in the menu
            yield return Until(() => Object.FindObjectOfType<MenuManager>() != null, 30f);
            Check("reload: back at the main menu", () => Object.FindObjectOfType<MenuManager>() != null ? null : "it never came up");
        }

        static IEnumerator ReloadChecks(int company)
        {
            Expected x = null;
            Check("reload: the setup's details are there", () => { x = JsonConvert.DeserializeObject<Expected>(File.ReadAllText(ExpectedPath)); return x != null && x.ShipId > 0 && x.OutId > 0 ? null : "they aren't"; });
            if (x == null) yield break;
            File.Delete(ExpectedPath); // so an old one can't be used by mistake
            bool Same(int id, int coat, string name) => Store.All.TryGetValue(id, out var d) && d.Coat == coat && d.Name == name;
            string Both() => $"the ship's: {Copies(x.ShipId)}; the other: {Copies(x.OutId)}";

            Check("after loading: both have the same names and coats", () => Same(x.ShipId, x.ShipCoat, x.ShipName) && Same(x.OutId, x.OutCoat, x.OutName) ? null : string.Join(", ", Store.All.Values.Select(d => $"{d.Id} {d.Name} {d.Coat}")));
            Check("after loading, in orbit: one is a figurine in the ship, and the other isn't here", () =>
                Copies(x.ShipId) == "1 figurine in the ship, 0 figurine outside, 0 awake in the ship, 0 outdoors" && Copies(x.OutId) == "0 figurine in the ship, 0 figurine outside, 0 awake in the ship, 0 outdoors" && Object.FindObjectsOfType<Jar>().Length == 0
                    ? null : $"{Both()}; {Object.FindObjectsOfType<Jar>().Length} jars");
            yield return Land(company);
            yield return Until(() => Pegasus.All.Count > 1, 12f);
            yield return Wait(3f);
            Check("after loading, at the Company: each is back where it was, with one of each", () =>
                Copies(x.ShipId) == "0 figurine in the ship, 0 figurine outside, 1 awake in the ship, 0 outdoors" && Copies(x.OutId) == "0 figurine in the ship, 0 figurine outside, 0 awake in the ship, 1 outdoors" ? null : Both());
            var o = Pegasus.All.FirstOrDefault(p => p.Data?.Id == x.OutId);
            Check("after loading: the one outdoors is where it was left", () => o == null ? "it isn't there" : Near(Flat(o.transform.position - new Vector3(x.X, x.Y, x.Z)), 0f, 1f, "distance"));
            yield return Leave();
            yield return Wait(4f);
            Check("after loading, back in orbit: both are still saved, unchanged", () =>
            {
                Store.Load();
                return Same(x.ShipId, x.ShipCoat, x.ShipName) && Same(x.OutId, x.OutCoat, x.OutName) && Store.All.Count == 2 && Store.All[x.OutId].Stays ? null : string.Join(", ", Store.All.Values.Select(d => $"{d.Id} {d.Name} stays {d.Stays}"));
            });
        }

        static void GoOutdoors(PlayerControllerB me, Vector3 at)
        {
            me.isInElevator = false; me.isInHangarShipRoom = false; me.isInsideFactory = false;
            me.TeleportPlayer((Pegasus.Ground(at, 3f, 8f, out var hit) ? hit.point : at) + Vector3.up * 0.1f);
        }

        /// <summary>Open, level ground at the Company, away from the ship and with room for a pegasus.</summary>
        static Vector3 OpenSpot()
        {
            var ship = StartOfRound.Instance.elevatorTransform.position;
            int solid = StartOfRound.Instance.collidersAndRoomMaskAndDefault;
            for (float r = 14f; r < 45f; r += 2f)
                for (float a = 0f; a < 360f; a += 15f)
                {
                    var at = ship + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r;
                    if (!Physics.Raycast(at + Vector3.up * 6f, Vector3.down, out var hit, 14f, solid, QueryTriggerInteraction.Ignore) || hit.normal.y < 0.99f) continue;
                    if (Physics.CheckSphere(hit.point + Vector3.up * 3.7f, 3.5f, solid, QueryTriggerInteraction.Ignore)) continue;
                    return hit.point;
                }
            return ship + Vector3.forward * 20f;
        }
    }
}
