using System;
using System.Linq;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>Whether a fly-by-itself key works: always, never, once the crew has bought it in the store, or (0.6.22, the
    /// default) once the crew has researched it with Company R&amp;D, which falls back to the store without Company R&amp;D.
    /// The numbers are sent to the other players, so new values only go on the end.</summary>
    internal enum FlyAccess { On, Off, StorePurchase, CompanyRnD }

    /// <summary>The two fly-by-itself trips (0.6.19, the owner's ask: "the pegasus should have a fly to main door option, and both
    /// should be able to enabled/disabled from config (or set to be a store purchase)"). Each has its own setting, On, Off,
    /// StorePurchase or CompanyRnD (0.6.22, the default; the owner's pack rule: "money buys gear, scrap buys progression"), and
    /// only the host's counts. With CompanyRnD and Company R&amp;D installed it's a one-level research project (CrdResearch),
    /// paid in scrap; without Company R&amp;D it's StorePurchase. With StorePurchase it works once the crew has bought it at the terminal, the
    /// way hay is bought (Haynet): a ship-wide purchase, made by the host, saved with the ship in orbit like hay, sent to every
    /// player, and lost when the crew is fired, like the game's own ship upgrades. LethalLib's unlockables aren't used: they're
    /// registered at start-up, so a player whose own setting differed from the host's would have a different list of ship
    /// unlockables, and the game matches those by their place in the list.</summary>
    internal static class FlyUnlocks
    {
        internal enum Trip { Ship = 0, Door = 1 }
        internal static readonly string[] Names = { "Ship homing", "Main door homing" };
        /// <summary>The store lines, as Store Sections finds them ("* name  //  Price: $n").</summary>
        internal static readonly string[] Lines = { "Ship homing (pegasus)", "Main door homing (pegasus)" };
        /// <summary>Their Company R&amp;D projects (0.6.22).</summary>
        internal static readonly string[] CrdIds = { "pegasus.shiphoming", "pegasus.doorhoming" };
        static readonly string[] SaveKeys = { "Pegasus_FlyBackBought", "Pegasus_FlyToDoorBought" };

        // the host's settings and purchases, as the host last told us (a player who isn't the host)
        static readonly FlyAccess[] hostMode = new FlyAccess[2];
        static readonly int[] hostPrice = new int[2];
        static readonly bool[] bought = new bool[2];
        static bool heard;

        static ConfigEntry<FlyAccess> ModeSetting(Trip t) => t == Trip.Ship ? Plugin.C.FlyBack : Plugin.C.FlyToDoor;
        static ConfigEntry<int> PriceSetting(Trip t) => t == Trip.Ship ? Plugin.C.FlyBackPrice : Plugin.C.FlyToDoorPrice;

        /// <summary>The host's setting (our own until the host has told us).</summary>
        internal static FlyAccess Mode(Trip t) => Net.IsHost || !heard ? ModeSetting(t).Value : hostMode[(int)t];
        internal static int Price(Trip t) => Mathf.Clamp(Net.IsHost || !heard ? PriceSetting(t).Value : hostPrice[(int)t], 0, 10000);
        internal static bool Bought(Trip t) => bought[(int)t];
        /// <summary>It's a Company R&amp;D project on this ship: the host's setting is CompanyRnD and Company R&amp;D has it (its
        /// TurnOff follows the host's setting and is sent to everyone).</summary>
        internal static bool FromCrd(Trip t) => Mode(t) == FlyAccess.CompanyRnD && CrdResearch.HomingOn(CrdIds[(int)t]);
        /// <summary>Sold in the store: StorePurchase, or CompanyRnD without Company R&amp;D (the fallback).</summary>
        internal static bool InStore(Trip t) => Mode(t) == FlyAccess.StorePurchase || Mode(t) == FlyAccess.CompanyRnD && !FromCrd(t);
        internal static bool Researched(Trip t) => FromCrd(t) && CrdResearch.Level(CrdIds[(int)t]) > 0;
        /// <summary>A purchase made before (in the store, or before the ship had Company R&amp;D) still counts, unless it's Off.</summary>
        internal static bool Allowed(Trip t) => Mode(t) == FlyAccess.On || Mode(t) != FlyAccess.Off && Bought(t) || Researched(t);
        internal static bool ForSale(Trip t) => InStore(t) && !Bought(t);

        /// <summary>What the rider is told when the key doesn't work.</summary>
        internal static string Why(Trip t) => Mode(t) == FlyAccess.Off
            ? (t == Trip.Ship ? "Flying back to the ship is turned off" : "Flying to the main entrance is turned off")
            : FromCrd(t) ? $"Research {Names[(int)t]} with Company R&D first"
            : $"Buy {Names[(int)t]} in the terminal store first (${Price(t)})";

        /// <summary>Everyone, as a game starts (with the haynet): the host loads the purchases; the others hear them from the host.</summary>
        internal static void Make()
        {
            heard = false;
            bought[0] = bought[1] = false;
            if (!Net.IsHost) return;
            try
            {
                string file = GameNetworkManager.Instance.currentSaveFileName;
                for (int i = 0; i < 2; i++) bought[i] = ES3.Load(SaveKeys[i], file, false);
                if (bought.Any(b => b)) Plugin.Log.LogInfo($"Loaded from the save: {string.Join(", ", Enumerable.Range(0, 2).Where(i => bought[i]).Select(i => Names[i]))} bought");
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't load the homing purchases: {e.Message}"); }
        }

        /// <summary>Host, while saving in orbit.</summary>
        internal static void Save()
        {
            try
            {
                string file = GameNetworkManager.Instance.currentSaveFileName;
                for (int i = 0; i < 2; i++) ES3.Save(SaveKeys[i], bought[i], file);
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't save the homing purchases: {e.Message}"); }
        }

        /// <summary>Everyone, when the crew is fired: what was bought goes with the rest of the ship's things.</summary>
        internal static void Fired()
        {
            if (bought.Any(b => b)) Plugin.Log.LogInfo("Fired: the homing purchases were lost");
            bought[0] = bought[1] = false;
            if (Net.IsHost) { Net.SendFly(); Save(); }
        }

        /// <summary>A player who isn't the host: what the host says.</summary>
        internal static void Heard(FlyAccess ship, FlyAccess door, bool shipBought, bool doorBought, int shipPrice, int doorPrice)
        {
            if (!heard) Plugin.Log.LogInfo($"The host says: fly back to the ship {ship}{(shipBought ? " (bought)" : "")}, fly to the main entrance {door}{(doorBought ? " (bought)" : "")}");
            heard = true;
            hostMode[0] = ship; hostMode[1] = door; bought[0] = shipBought; bought[1] = doorBought; hostPrice[0] = shipPrice; hostPrice[1] = doorPrice;
        }

        /// <summary>Host: a player has bought one at the terminal.</summary>
        internal static void Buy(Trip t)
        {
            var term = Object.FindObjectOfType<Terminal>();
            int price = Price(t);
            if (term == null || !ForSale(t) || term.groupCredits < price) return;
            term.groupCredits -= price;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            bought[(int)t] = true;
            Plugin.Log.LogInfo($"{Names[(int)t]} was bought for ${price}");
            Net.SendFly();
        }

        /// <summary>Host: a change to these settings (LethalConfig changes them during a game) reaches everyone at once.</summary>
        internal static void Watch()
        {
            void Changed(object _, EventArgs __)
            {
                if (Net.IsHost && StartOfRound.Instance != null) { CrdResearch.HomingTurnOff(); Net.SendFly(); }
            }
            Plugin.C.FlyBack.SettingChanged += Changed; Plugin.C.FlyToDoor.SettingChanged += Changed;
            Plugin.C.FlyBackPrice.SettingChanged += Changed; Plugin.C.FlyToDoorPrice.SettingChanged += Changed;
        }

        // ---------------- the terminal ----------------
        static TerminalNode node;

        static TerminalNode Answer(Terminal term, Trip t)
        {
            int i = (int)t, price = Price(t);
            string key = Cargo.KeyName(t == Trip.Ship ? Plugin.C.FlyBackKey.Value : Plugin.C.FlyToDoorKey.Value);
            string what = t == Trip.Ship ? "fly you back to the ship" : "fly you to the main entrance";
            string text;
            if (Mode(t) == FlyAccess.On) text = $"Your pegasus already knows how to {what}: press [{key}] while riding outdoors.";
            else if (Mode(t) == FlyAccess.Off) text = $"{Names[i]} isn't sold on this ship.";
            else if (Bought(t) || Researched(t)) text = $"You already have {Names[i]}: press [{key}] while riding outdoors.";
            else if (FromCrd(t)) text = $"{Names[i]} isn't sold on this ship: research it with Company R&D (CRD PROJECTS), paid in scrap. Then press [{key}] while riding outdoors.";
            else if (term.groupCredits < price) text = $"You don't have enough credits. {Names[i]} costs ${price}, and you have ${term.groupCredits}.";
            else
            {
                text = $"Bought {Names[i]} for ${price}. Your pegasi can now {what} by themselves: press [{key}] while riding outdoors.\n\nIt stays with the ship.";
                Net.Act("flybuy", (ulong)i);
            }
            if (node == null) { node = ScriptableObject.CreateInstance<TerminalNode>(); node.name = "PegasusHoming"; node.hideFlags = HideFlags.HideAndDontSave; }
            node.clearPreviousText = true; node.maxCharactersToType = 35;
            node.displayText = "\n\n\n" + text + "\n\n";
            return node;
        }

        /// <summary>"ship homing" or "buy ship homing"; "main door homing" or "door homing", with or without "buy".</summary>
        internal static Trip? Typed(string typed)
        {
            var words = new string((typed ?? "").ToLowerInvariant().Where(ch => char.IsLetter(ch) || ch == ' ').ToArray()).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            if (words.Count > 0 && words[0] == "buy") words.RemoveAt(0);
            string s = string.Join(" ", words);
            if (s == "ship homing" || s == "shiphoming") return Trip.Ship;
            if (s == "main door homing" || s == "door homing" || s == "maindoor homing" || s == "main entrance homing") return Trip.Door;
            return null;
        }

        [HarmonyPatch(typeof(Terminal))]
        internal static class TerminalPatches
        {
            [HarmonyPrefix, HarmonyPatch("ParsePlayerSentence"), HarmonyPriority(Priority.High)]
            static bool Buy(Terminal __instance, ref TerminalNode __result)
            {
                if (__instance.currentNode != null && __instance.currentNode.overrideOptions) return true; // it's asking them to confirm something else
                string all = __instance.screenText.text;
                if (__instance.textAdded <= 0 || __instance.textAdded > all.Length) return true;
                var t = Typed(all.Substring(all.Length - __instance.textAdded));
                if (t == null) return true;
                __result = Answer(__instance, t.Value);
                return false;
            }

            /// <summary>Lists the ones for sale at the end of the store's list of items, after hay.</summary>
            [HarmonyPrefix, HarmonyPatch("TextPostProcess")]
            static void List(ref string modifiedDisplayText)
            {
                const string items = "[buyableItemsList]";
                if (modifiedDisplayText == null || !modifiedDisplayText.Contains(items)) return;
                string add = "";
                foreach (Trip t in new[] { Trip.Ship, Trip.Door })
                    if (ForSale(t)) add += $"\n* {Lines[(int)t]}  //  Price: ${Price(t)}";
                add += Upgrades.StoreLines(); // the pegasus upgrades come after the homing lines (0.6.20)
                // after hay's line, which Haynet puts straight after the item list
                string hay = $"\n* {StoreSectionsSupport.HayLine}  //  Price: ${Plugin.C.HayPrice.Value}";
                int at = modifiedDisplayText.IndexOf(items + hay, StringComparison.Ordinal);
                modifiedDisplayText = at >= 0 ? modifiedDisplayText.Insert(at + items.Length + hay.Length, add) : modifiedDisplayText.Replace(items, items + add);
            }
        }
    }
}
