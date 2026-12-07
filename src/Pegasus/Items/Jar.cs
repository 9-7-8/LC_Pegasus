using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LethalLib.Modules;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>The old pegasus jar, kept only so saves from 0.2.0 and older still load right (her ask, 2026-12-06: "just remove
    /// the jar entirely"). It can't be bought, seen or picked up. The game saves items by their place in its list of every item,
    /// and LethalLib lists shop items before other items, so taking the jar out of that list would move every item after it
    /// and swap them in old saves (bags, carrots, figurines, other mods' items). So it's still registered the same way, as a
    /// shop item, and then taken out of the store.
    /// When an old jar loads, the host pays its price back to the crew, turns a full one into a figurine of its pegasus where
    /// the jar stood, and removes the jar.</summary>
    internal class Jar : GrabbableObject
    {
        internal static Item Item;
        /// <summary>The jar's price in the old settings, read once at start before they're cleared out.</summary>
        internal static int Refund = 120;

        /// <summary>Which pegasus was inside: its number; -1 = empty, 0 = not known.</summary>
        internal int Peg;
#if DEBUG
        internal static int Migrated, Refunded; // for the test
        internal static (int Peg, Vector3 At, bool InShip) LastFigurine;
#endif

        internal static void Register()
        {
            var prefab = NetworkPrefabs.CreateNetworkPrefab("Pegasus_Jar"); // the same name as before, so it matches old saves and other players
            ParentSync.Off(prefab); // like the game's own items (5gj)
            int props = LayerMask.NameToLayer("Props"); if (props >= 0) prefab.layer = props;
            var audio = prefab.AddComponent<AudioSource>(); // the game's item code plays sounds through it
            audio.playOnAwake = false;

            Item = ScriptableObject.CreateInstance<Item>();
            Item.name = "Pegasus_JarItem"; Item.itemName = "Pegasus jar"; Item.spawnPrefab = prefab;
            Item.weight = 1f; Item.isScrap = false; Item.canBeGrabbedBeforeGameStart = false; Item.itemSpawnsOnGround = true;
            Item.saveItemVariable = true; Item.syncUseFunction = false; Item.requiresBattery = false;
            Item.toolTips = new string[0];
            Item.meshVariants = new Mesh[0]; Item.materialVariants = new Material[0]; Item.clinkAudios = new AudioClip[0];
            Item.spawnPositionTypes = new List<ItemGroup>();

            // The game logs "Scan node is missing for item!" for an item without one (seen loading a real 0.2.0 save, 2026-12-07).
            // This one has no collider and no range, so the scan never finds it.
            var node = new GameObject("ScanNode"); node.transform.SetParent(prefab.transform, false);
            var scan = node.AddComponent<ScanNodeProperties>();
            scan.headerText = ""; scan.subText = ""; scan.maxRange = 0; scan.minRange = 0; scan.nodeType = 0; scan.requiresLineOfSight = true;

            var j = prefab.AddComponent<Jar>();
            j.grabbable = false; j.grabbableToEnemies = false; j.itemProperties = Item;
            prefab.AddComponent<Findable>();
            NetworkPrefabs.RegisterNetworkPrefab(prefab);
            Items.RegisterShopItem(Item, null, null, null, Refund);
        }

        public override void Start()
        {
            base.Start();
            grabbable = false;
            if (Net.IsHost) StartCoroutine(Migrate());
        }

        /// <summary>Host, a moment after an old jar has loaded (from a save, or from somewhere another mod kept it).</summary>
        IEnumerator Migrate()
        {
            yield return new WaitForSeconds(1f);
            if (!IsSpawned) yield break;
            var term = FindObjectOfType<Terminal>();
            if (term != null && Refund > 0)
            {
                term.groupCredits += Refund;
                term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
#if DEBUG
                Refunded += Refund;
#endif
            }
            string what = "empty";
            // There's only ever one of each pegasus: a jar of one that's already somewhere else is just refunded
            if (Peg > 0 && !Pegasus.All.Any(p => p != null && p.Data?.Id == Peg) && !FindObjectsOfType<Figurine>().Any(f => f.Peg == Peg))
            {
                var d = Store.Get(Peg); d.Stays = d.Kept = false;
                var f = Figurine.Make(d, Floor(), transform.eulerAngles.y, transform.parent, isInElevator, isInShipRoom, isInFactory);
#if DEBUG
                LastFigurine = (Peg, f.transform.position, f.isInShipRoom); // it can wake within the same frame on a landed ship
#endif
                what = $"{d.Name} is a figurine there now";
            }
            Plugin.Log.LogInfo($"An old pegasus jar was paid back ({Refund} credits) and taken away: {what}");
#if DEBUG
            Migrated++;
#endif
            NetworkObject.Despawn(true);
        }

        /// <summary>Where the figurine goes: on the floor right under the jar (in the ship, looked for from just under its
        /// ceiling, as a jar can be part-way through the floor while it settles).</summary>
        Vector3 Floor()
        {
            var at = transform.position; var sor = StartOfRound.Instance;
            var from = at + Vector3.up * 1f;
            if ((isInShipRoom || isInElevator) && sor != null)
            {
                var local = sor.elevatorTransform.InverseTransformPoint(at);
                from = sor.elevatorTransform.TransformPoint(new Vector3(local.x, 2.5f, local.z));
            }
            return sor != null && Physics.Raycast(from, Vector3.down, out var hit, 8f, sor.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore) ? hit.point + Vector3.up * 0.05f : at;
        }

        /// <summary>The old save number: above 0 is the pegasus inside, -1 empty, -2 or less empty but home to pegasus 1, 2, 3...</summary>
        public override int GetItemDataToSave() => Peg;
        public override void LoadItemSaveData(int saveData) => Peg = saveData < -1 ? -1 : saveData;

        /// <summary>Takes the jar out of the store each time a terminal starts (LethalLib adds it back to every new terminal).</summary>
        [HarmonyPatch(typeof(Terminal), "Start")]
        internal static class NotForSale
        {
            static void Postfix()
            {
                try { Items.RemoveShopItem(Item); }
                catch (System.Exception e) { Plugin.Log.LogWarning($"Couldn't take the old jar out of the store: {e.Message}"); }
            }
        }
    }
}
