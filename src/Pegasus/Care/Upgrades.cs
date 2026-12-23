using System;
using System.Linq;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>How the three pegasus upgrades are had: researched with Company R&amp;D (paid in scrap), or bought in the store.</summary>
    internal enum UpgradeSale { CompanyRnD, Store }

    /// <summary>Three upgrades for every tame pegasus on the ship (0.6.20, the owner's ask: "If you have CRD, then you can use
    /// scrap to improve (each a different research project) flight speed, hay consumption (can carry heavier things and uses
    /// less food), and health. If no crd, then you just pay to buy those improvements instead." Her rule: money buys gear,
    /// scrap buys progression). A store purchase is level 1; with Company R&amp;D they're researched level after level with no
    /// cap (0.6.21). Each level closes a share of what's left to a limit, so every level still helps and nothing breaks:
    /// - Swift wings: speed in the air (walking is the same) 2.5 - 1.5 x (5/6)^n: 1.25x, 1.46x, 1.63x ... never past 2.5x.
    /// - Strong back: food use 0.2 + 0.8 x 0.6^n: 68%, 49%, 37% ... never below 20%; weight's slowdown 0.5^n: half, a quarter...
    /// - Hardy heart: health 10 - 9 x (17/18)^n: 1.5x, 1.97x, 2.42x ... never past 10x (each hit takes 1/that).
    /// With Company R&amp;D installed and [Company R&amp;D] UpgradesFrom = CompanyRnD (the default) each is its own research
    /// project (CrdResearch). Otherwise each is a ship-wide store purchase in the Pegasus section, done the way Ship homing is
    /// (FlyUnlocks): the host buys it, saves it with the ship in orbit, tells everyone, and loses it when the crew is fired.</summary>
    internal static class Upgrades
    {
        internal enum Kind { Speed = 0, Hay = 1, Health = 2 }
        internal const int Count = 3;
        internal static readonly string[] Names = { "Swift wings", "Strong back", "Hardy heart" };
        /// <summary>The store lines, as Store Sections finds them ("* name  //  Price: $n").</summary>
        internal static readonly string[] Lines = { "Swift wings (pegasus)", "Strong back (pegasus)", "Hardy heart (pegasus)" };
        internal static readonly string[] CrdIds = { "pegasus.flightspeed", "pegasus.strongback", "pegasus.health" };
        internal static readonly string[] Effects =
        {
            "Tame pegasi fly 25% faster.",
            "Tame pegasi eat a third less, and what they carry slows them half as much.",
            "Tame pegasi have 50% more health: every hit takes a third less.",
        };
        /// <summary>The same for Company R&amp;D's levels.</summary>
        internal static readonly string[] CrdEffects =
        {
            "Tame pegasi fly faster: 25% at the first level, more at each level after, up to 2.5 times as fast.",
            "Tame pegasi eat less (a third less at the first level, down to a fifth of their usual food), and what they carry slows them less (half as much, then a quarter...).",
            "Tame pegasi have more health: 50% more at the first level, more at each level after, up to 10 times as much.",
        };
        static readonly string[] SaveKeys = { "Pegasus_UpgSpeed", "Pegasus_UpgStrongBack", "Pegasus_UpgHealth" };

        // value at level n = limit + (1 - limit) x keep^n (see above)
        internal const float SpeedLimit = 2.5f, SpeedKeep = 5f / 6f, FoodLimit = 0.2f, FoodKeep = 0.6f, WeightKeep = 0.5f, HealthLimit = 10f, HealthKeep = 17f / 18f;
        internal static float AtLevel(int n, float limit, float keep) => n <= 0 ? 1f : limit + (1f - limit) * Mathf.Pow(keep, Mathf.Min(n, 10000));

        // what the host last told us (a player who isn't the host)
        static readonly int[] hostPrice = new int[Count];
        static readonly bool[] bought = new bool[Count];
        static bool heard;

        static ConfigEntry<int> PriceSetting(Kind k) => k == Kind.Speed ? Plugin.C.SpeedUpgradePrice : k == Kind.Hay ? Plugin.C.HayUpgradePrice : Plugin.C.HealthUpgradePrice;

        internal static int Price(Kind k) => Mathf.Clamp(Net.IsHost || !heard ? PriceSetting(k).Value : hostPrice[(int)k], 0, 10000);
        internal static bool Bought(Kind k) => bought[(int)k];
        /// <summary>Researched with Company R&amp;D rather than bought (the host's setting, as Company R&amp;D sends it).</summary>
        internal static bool FromCrd(Kind k) => CrdResearch.UpgradeOn(CrdIds[(int)k]);
        /// <summary>The level the crew has: 0 = none; a store purchase is 1, and still counts if the ship later gets Company R&amp;D.</summary>
        internal static int Level(Kind k) => Math.Max(bought[(int)k] ? 1 : 0, FromCrd(k) ? CrdResearch.Level(CrdIds[(int)k]) : 0);
        internal static bool Has(Kind k) => Level(k) > 0;
        internal static bool ForSale(Kind k) => !FromCrd(k) && !bought[(int)k];

        /// <summary>The rider's game: speed in the air.</summary>
        internal static float AirSpeed => AtLevel(Level(Kind.Speed), SpeedLimit, SpeedKeep);
        /// <summary>The host: how much of its usual food it uses.</summary>
        internal static float Food => AtLevel(Level(Kind.Hay), FoodLimit, FoodKeep);
        /// <summary>The rider's game: how much of the usual slowdown weight gives.</summary>
        internal static float Weight => AtLevel(Level(Kind.Hay), 0f, WeightKeep);
        /// <summary>The host: how much of each hit it takes.</summary>
        internal static float Hits => 1f / AtLevel(Level(Kind.Health), HealthLimit, HealthKeep);

        /// <summary>Everyone, as a game starts: the host loads the purchases; the others hear them from the host.</summary>
        internal static void Make()
        {
            heard = false;
            for (int i = 0; i < Count; i++) bought[i] = false;
            if (!Net.IsHost) return;
            try
            {
                string file = GameNetworkManager.Instance.currentSaveFileName;
                for (int i = 0; i < Count; i++) bought[i] = ES3.Load(SaveKeys[i], file, false);
                if (bought.Any(b => b)) Plugin.Log.LogInfo($"Loaded from the save: {string.Join(", ", Enumerable.Range(0, Count).Where(i => bought[i]).Select(i => Names[i]))} bought");
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't load the pegasus upgrades: {e.Message}"); }
        }

        /// <summary>Host, while saving in orbit.</summary>
        internal static void Save()
        {
            try
            {
                string file = GameNetworkManager.Instance.currentSaveFileName;
                for (int i = 0; i < Count; i++) ES3.Save(SaveKeys[i], bought[i], file);
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't save the pegasus upgrades: {e.Message}"); }
        }

        /// <summary>Everyone, when the crew is fired: bought upgrades go with the ship's things (Company R&amp;D's research is its own).</summary>
        internal static void Fired()
        {
            if (bought.Any(b => b)) Plugin.Log.LogInfo("Fired: the bought pegasus upgrades were lost");
            for (int i = 0; i < Count; i++) bought[i] = false;
            if (Net.IsHost) { Net.SendUpgrades(); Save(); }
        }

        /// <summary>A player who isn't the host: what the host says.</summary>
        internal static void Heard(bool[] isBought, int[] prices)
        {
            if (!heard && isBought.Any(b => b)) Plugin.Log.LogInfo($"The host says these pegasus upgrades are bought: {string.Join(", ", Enumerable.Range(0, Count).Where(i => isBought[i]).Select(i => Names[i]))}");
            heard = true;
            for (int i = 0; i < Count; i++) { bought[i] = isBought[i]; hostPrice[i] = prices[i]; }
        }

        /// <summary>Host: a player has bought one at the terminal.</summary>
        internal static void Buy(Kind k)
        {
            var term = Object.FindObjectOfType<Terminal>();
            int price = Price(k);
            if (term == null || !ForSale(k) || term.groupCredits < price) return;
            term.groupCredits -= price;
            term.SyncGroupCreditsClientRpc(term.groupCredits, term.numberOfItemsInDropship);
            bought[(int)k] = true;
            Plugin.Log.LogInfo($"{Names[(int)k]} was bought for ${price}");
            Net.SendUpgrades();
        }

        /// <summary>Host: a price change (LethalConfig changes them during a game) reaches everyone at once.</summary>
        internal static void Watch()
        {
            void Changed(object _, EventArgs __) { if (Net.IsHost && StartOfRound.Instance != null) Net.SendUpgrades(); }
            Plugin.C.SpeedUpgradePrice.SettingChanged += Changed; Plugin.C.HayUpgradePrice.SettingChanged += Changed; Plugin.C.HealthUpgradePrice.SettingChanged += Changed;
        }

        /// <summary>The store's lines for the ones for sale (FlyUnlocks puts them after the homing lines).</summary>
        internal static string StoreLines()
        {
            string add = "";
            for (int i = 0; i < Count; i++) if (ForSale((Kind)i)) add += $"\n* {Lines[i]}  //  Price: ${Price((Kind)i)}";
            return add;
        }

        // ---------------- the terminal ----------------
        static TerminalNode node;

        static TerminalNode Answer(Terminal term, Kind k)
        {
            int i = (int)k, price = Price(k);
            string text;
            if (FromCrd(k)) text = Has(k) ? $"Your crew has researched {Names[i]} to level {Level(k)}. Research it further with Company R&D, paid in scrap." : $"{Names[i]} isn't sold here: research Pegasus {Names[i].ToLowerInvariant()} with Company R&D, paid in scrap, as many levels as you like.";
            else if (Bought(k)) text = $"You already have {Names[i]}. {Effects[i]}";
            else if (term.groupCredits < price) text = $"You don't have enough credits. {Names[i]} costs ${price}, and you have ${term.groupCredits}.";
            else
            {
                text = $"Bought {Names[i]} for ${price}. {Effects[i]}\n\nIt stays with the ship.";
                Net.Act("upgbuy", (ulong)i);
            }
            if (node == null) { node = ScriptableObject.CreateInstance<TerminalNode>(); node.name = "PegasusUpgrade"; node.hideFlags = HideFlags.HideAndDontSave; }
            node.clearPreviousText = true; node.maxCharactersToType = 35;
            node.displayText = "\n\n\n" + text + "\n\n";
            return node;
        }

        /// <summary>"swift wings", "strong back" or "hardy heart", with or without "buy" first and "pegasus" after.</summary>
        internal static Kind? Typed(string typed)
        {
            var words = new string((typed ?? "").ToLowerInvariant().Where(ch => char.IsLetter(ch) || ch == ' ').ToArray()).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            if (words.Count > 0 && words[0] == "buy") words.RemoveAt(0);
            if (words.Count > 0 && words[words.Count - 1] == "pegasus") words.RemoveAt(words.Count - 1);
            string s = string.Join("", words);
            if (s == "swiftwings") return Kind.Speed;
            if (s == "strongback") return Kind.Hay;
            if (s == "hardyheart") return Kind.Health;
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
                var k = Typed(all.Substring(all.Length - __instance.textAdded));
                if (k == null) return true;
                __result = Answer(__instance, k.Value);
                return false;
            }
        }
    }
}
