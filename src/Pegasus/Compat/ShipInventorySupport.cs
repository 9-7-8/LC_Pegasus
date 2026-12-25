using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx.Bootstrap;
using GameNetcodeStuff;
using HarmonyLib;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>ShipInventoryUpdated (soft dependency). With it installed and the ship's chute there (bought, or unlocked from the start by
    /// its own setting), U puts what's in the saddlebags straight into its ship inventory instead of onto the ship's floor. Each item
    /// is checked the way its chute checks a held item (its blacklist, room left, used up, a body, no prefab); one it would refuse
    /// goes onto the floor as before. Nothing may be lost, so an item only leaves its bag once the ship inventory really has it
    /// (its list has grown; it's a network list the host owns, so everyone sees it); if that doesn't happen within 3 s, the items
    /// go onto the floor. Everything is found by name at run time, so Pegasus doesn't need the DLL and any error means the floor.
    /// Host only: it's called from Cargo.Unload (U) and Cargo.IntoShip (take-off), which only the host runs. At take-off
    /// the items go onto the ship's floor before the ship inventory has them; Finish then takes them from there.</summary>
    internal static class ShipInventorySupport
    {
        internal const string Guid = "org.lethalcompanymodding.shipinventoryupdated";

        static bool tried, ready;
        static Type dataType;
        static MethodInfo add, remove, convert, chuteUnlocked;
        static FieldInfo instance, config;
        static PropertyInfo count;

        /// <summary>The items being put in right now (waiting for the ship inventory to show them): not unloaded twice.</summary>
        static readonly HashSet<ulong> pending = new HashSet<ulong>();

        internal static bool Installed => Chainloader.PluginInfos.ContainsKey(Guid);
        internal static bool Pending(ulong id) => pending.Contains(id);

        static bool Ready()
        {
            if (tried) return ready;
            tried = true;
            try
            {
                var inv = TypeFinder.Find("ShipInventoryUpdated.Scripts.Inventory");
                var conv = TypeFinder.Find("ShipInventoryUpdated.Helpers.API.ItemConverter");
                var term = TypeFinder.Find("ShipInventoryUpdated.Patches.Terminal_Patches");
                var cfg = TypeFinder.Find("ShipInventoryUpdated.Configurations.Configuration");
                dataType = TypeFinder.Find("ShipInventoryUpdated.Objects.ItemData");
                if (inv != null)
                {
                    add = AccessTools.Method(inv, "Add");
                    remove = AccessTools.Method(inv, "Remove");
                    count = AccessTools.Property(inv, "Count");
                    instance = AccessTools.Field(inv, "_instance");
                }
                convert = conv != null ? AccessTools.Method(conv, "Convert", new[] { typeof(GrabbableObject), typeof(bool) }) : null;
                chuteUnlocked = term != null ? AccessTools.Method(term, "IsChuteUnlocked") : null;
                config = cfg != null ? AccessTools.Field(cfg, "Instance") : null;
                ready = dataType != null && add != null && remove != null && count != null && instance != null && convert != null && chuteUnlocked != null;
                if (ready) Plugin.Log.LogInfo("ShipInventoryUpdated: U puts what's in the saddlebags straight into the ship inventory");
                else Plugin.Log.LogWarning("ShipInventoryUpdated is installed, but this version doesn't have what Pegasus needs, so U puts the saddlebags' items on the ship's floor");
            }
            catch (Exception e)
            {
                ready = false;
                Plugin.Log.LogWarning("Couldn't find ShipInventoryUpdated's ship inventory (U puts the saddlebags' items on the ship's floor): " + e.GetBaseException().Message);
            }
            return ready;
        }

        /// <summary>The ship inventory is there and the ship has its chute.</summary>
        static bool Open()
        {
            if (!Installed || !Ready()) return false;
            try { return instance.GetValue(null) != null && (bool)chuteUnlocked.Invoke(null, null); }
            catch { return false; }   // can't be asked: the items go onto the ship's floor, as without the mod
        }

        static int Count() => (int)count.GetValue(null);

        /// <summary>One of its settings (a CSync entry or a plain one), or null.</summary>
        static object Setting(string group, string name)
        {
            try
            {
                var all = config?.GetValue(null);
                var g = all == null ? null : AccessTools.Field(all.GetType(), group)?.GetValue(all);
                var entry = g == null ? null : AccessTools.Field(g.GetType(), name)?.GetValue(g);
                return entry == null ? null : AccessTools.Property(entry.GetType(), "Value")?.GetValue(entry);
            }
            catch { return null; }   // a setting that can't be read is treated as not set
        }

        /// <summary>What its chute would say yes to, held in a hand (InteractionHelper's checks, apart from the hand).</summary>
        static bool Takes(GrabbableObject item)
        {
            if (item == null || !item.IsSpawned || item.itemUsedUp || item.isHeld || item.heldByPlayerOnServer || item is RagdollGrabbableObject) return false;
            var props = item.itemProperties;
            if (props == null || props.spawnPrefab == null || props.spawnPrefab.GetComponent<RagdollGrabbableObject>() != null) return false;
            string name = (props.itemName ?? "").ToLower();
            if (Setting("Chute", "Blacklist") is string list)
                foreach (var each in list.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                    try { if (Regex.IsMatch(name, "^" + each.Trim().ToLower() + "$")) return false; }
                    catch (ArgumentException) { /* its own bad pattern: the chute would throw too; skip it */ }
            return true;
        }

        /// <summary>Host: puts as many of these as it will take into the ship inventory, and says which. Those leave their bags once
        /// the ship inventory shows them (or go onto the floor if it never does); the rest are the caller's to put on the floor.</summary>
        internal static List<ulong> TryStore(Pegasus p, List<ulong> ids, PlayerControllerB who)
        {
            var taken = new List<(ulong id, GrabbableObject item, Array data)>();
            if (ids.Count == 0 || !Open() || Plugin.Runner == null) return new List<ulong>();
            try
            {
                int room = Setting("Inventory", "MaxItemCount") is int max ? max - Count() : int.MaxValue;
                foreach (var id in ids)
                {
                    var item = Net.Find<GrabbableObject>(id);
                    if (!Takes(item)) continue;
                    Array data;
                    try { data = convert.Invoke(null, new object[] { item, true }) as Array; }
                    catch (Exception e) { Plugin.Log.LogWarning($"ShipInventoryUpdated couldn't read {item.itemProperties.itemName}: {e.GetBaseException().Message}"); continue; }
                    if (data == null || data.Length == 0 || data.Length > room) continue;
                    room -= data.Length;
                    taken.Add((id, item, data));
                }
                if (taken.Count == 0) return new List<ulong>();
                var all = Array.CreateInstance(dataType, taken.Sum(t => t.data.Length));
                int at = 0;
                foreach (var t in taken) { Array.Copy(t.data, 0, all, at, t.data.Length); at += t.data.Length; }
                int before = Count();
                add.Invoke(null, new object[] { all });
                foreach (var t in taken) pending.Add(t.id);
                Plugin.Runner.StartCoroutine(Finish(p, taken, before + all.Length, who));
                return taken.Select(t => t.id).ToList();
            }
            catch (Exception e)
            {
                foreach (var t in taken) pending.Remove(t.id);
                Plugin.Log.LogWarning("Couldn't put the saddlebags' items in the ship inventory (they go on the ship's floor): " + e.GetBaseException().Message);
                return new List<ulong>();
            }
        }

        static IEnumerator Finish(Pegasus p, List<(ulong id, GrabbableObject item, Array data)> taken, int wanted, PlayerControllerB who)
        {
            bool In() { try { return Count() >= wanted; } catch { return false; } }   // can't count: after the wait below the items go onto the floor
            for (float end = Time.realtimeSinceStartup + 3f; !In() && Time.realtimeSinceStartup < end;) yield return null;
            foreach (var t in taken) pending.Remove(t.id);
            if (!In())
            {
                Plugin.Log.LogWarning("The ship inventory didn't take the saddlebags' items in time: they go on the ship's floor instead");
                if (p != null) Cargo.ToShipFloor(p, taken.Select(t => t.id).Where(p.Bagged.Contains).ToList(), who);
                yield break;
            }
            int n = 0;
            var back = new List<ulong>();
            foreach (var t in taken)
            {
                var item = t.item;
                if (item == null || !item.IsSpawned) { n++; continue; } // already gone: the ship inventory has it
                if (item.isHeld || item.heldByPlayerOnServer) { Take(t.data); continue; } // someone picked it up meanwhile: it isn't stored
                try
                {
                    item.isInShipRoom = false; item.scrapPersistedThroughRounds = true; // as its chute does: the inventory counts its value now
                    item.NetworkObject.Despawn(true);
                }
                catch (Exception e)
                {
                    Plugin.Log.LogWarning($"Couldn't take {item.itemProperties?.itemName} out of its saddlebag for the ship inventory (it goes on the ship's floor): {e.GetBaseException().Message}");
                    Take(t.data);
                    back.Add(t.id);
                    continue;
                }
                if (p != null) { p.Bagged.Remove(t.id); p.Packed.Remove(item); }
                n++;
            }
            if (p != null)
            {
                Cargo.Apply(p, null, who); // after the despawns, so no game ever unpacks one of them onto the ground
                Net.SendInfo(p);
                if (back.Count > 0) Cargo.ToShipFloor(p, back.Where(p.Bagged.Contains).ToList(), who);
            }
            if (n > 0) Plugin.Log.LogInfo($"Put {n} item(s) from the saddlebags in the ship inventory");
        }

        /// <summary>Takes these back out of the ship inventory (an item that isn't stored after all, so it isn't there twice).</summary>
        static void Take(Array data)
        {
            try { remove.Invoke(null, new object[] { data }); }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't take an entry back out of the ship inventory: " + e.GetBaseException().Message); }
        }
    }
}
