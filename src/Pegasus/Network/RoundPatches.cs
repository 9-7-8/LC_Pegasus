using System.Linq;
using HarmonyLib;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    [HarmonyPatch]
    internal static class RoundPatches
    {
        /// <summary>A lobby is loading: start clean, and the host reads the saved pegasi before the ship's items load.</summary>
        [HarmonyPatch(typeof(StartOfRound), "Awake"), HarmonyPrefix]
        static void Early() { Area.Known = false; Pegasus.All.Clear(); if (Net.IsHost) Store.Load(); } // before the ship's items load

        /// <summary>The lobby is up: hook the messages and make the things every lobby needs.</summary>
        [HarmonyPatch(typeof(StartOfRound), "Start"), HarmonyPostfix]
        static void Begin() { Net.Init(); Figurine.Borrow(); FlyUnlocks.Make(); Upgrades.Make(); Haynet.Make(); } // FlyUnlocks and Upgrades first: the haynet asks the host, which answers both

        /// <summary>The ship has landed: work out this moon's limits and hazards, and place its wild pegasi.</summary>
        [HarmonyPatch(typeof(StartOfRound), "OnShipLandedMiscEvents"), HarmonyPostfix]
        static void Landed() { Area.Work(); Hazard.Forget(); Wild.Landed(); }

        /// <summary>The ship starts to take off (every game runs this; ShipLeaveAutomatically goes through it too): tame pegasi
        /// become figurines in the ship before it moves (see Figurine.TakeOff).</summary>
        [HarmonyPatch(typeof(StartOfRound), "ShipLeave"), HarmonyPostfix]
        static void TakingOff() { try { Figurine.TakeOff(); } catch (System.Exception e) { Plugin.Log.LogError("Take-off figurines failed: " + e); } } // never break the game's ShipLeave

        // The last moon's limits are forgotten when the ship leaves: at the Company, a pegasus staying there is put back before
        // the ship has landed, and the 0.3.0 test found it judged by the moon before's limits, "outside the map" and moved 16 m.
        [HarmonyPatch(typeof(StartOfRound), "ShipHasLeft"), HarmonyPostfix]
        static void Left() { Area.Known = false; Net.LeaveBehind(); } // this happens on every game; the haynet keeps its hay

        /// <summary>Being fired: the game throws out everything on the ship, figurines too, so their pegasi are forgotten
        /// (saves aren't pruned any more, so this is where that happens).</summary>
        [HarmonyPatch(typeof(StartOfRound), "ResetShip"), HarmonyPostfix]
        static void Fired()
        {
            Haynet.Fired(); // every game: the net stays up, its hay goes
            FlyUnlocks.Fired(); // every game: Ship homing and Main door homing go too
            Upgrades.Fired(); // and the bought upgrades
            if (!Net.IsHost) return;
            // ones staying at the Company are Company R&D's to keep or lose (CompanyStay.FiredPatch)
            bool Goes(PegData d) => !Pegasus.All.Any(p => p != null && p.Data?.Id == d.Id) && !(CompanyStay.KeptWhenFired && (d.Stays || d.Kept));
            var gone = Store.All.Values.Where(Goes).Select(d => d.Id).ToList();
            foreach (var id in gone) Store.All.Remove(id);
            int n = gone.Count;
            if (n > 0) Plugin.Log.LogInfo($"Fired: {n} pegasi went with the ship's things");
        }

        // Being fired doesn't take the haynet down: once hay has been bought, it stays for good.
        // Its hay is emptied in Fired above, and the game's reset after firing keeps our save keys.

        /// <summary>Before the game clears what was left outside.</summary>
        [HarmonyPatch(typeof(RoundManager), "DespawnPropsAtEndOfRound"), HarmonyPrefix]
        static void Cleared() => Net.LeaveBehind();

        /// <summary>The game is saving: the host saves the pegasi and the hay with it (in orbit only).</summary>
        [HarmonyPatch(typeof(GameNetworkManager), "SaveGame"), HarmonyPrefix]
        static void Saving()
        {
            if (!Net.IsHost || StartOfRound.Instance == null) return;
            // The game only saves the ship's items in orbit, and Company R&D only saves its stored items then too. Saving during a
            // visit could put pegasi out of step with their figurines. After a crash, or quitting, they all go back to the last save.
            if (!StartOfRound.Instance.inShipPhase) return;
            // A pegasus's details are only deleted when it's really gone (left behind, or dead), never here: a figurine can be
            // somewhere this can't see, like ShipInventory's chute, and would come back as a stranger.
            foreach (var f in Object.FindObjectsOfType<Figurine>()) if (f.Peg > 0 && !f.deactivated && Store.All.TryGetValue(f.Peg, out var d)) d.Stays = d.Kept = false;
            Store.Save();
            Haynet.Save();
            FlyUnlocks.Save();
            Upgrades.Save();
        }
    }
}
