using System;
using BepInEx.Bootstrap;
using HarmonyLib;
using LethalLib.Modules;
using UnityEngine;

namespace PegasusMod
{
    internal enum TamingUnlock { Free, CompanyRnD }
    internal enum BagSale { Store, CompanyRnD }

    /// <summary>Company R&amp;D research for Pegasus (queue 5hs; her Q59 answer, 2026-12-09: "All five, but make sure they can
    /// be controlled through a config so anyone can turn them off later"). Two settings in [Company R&amp;D]:
    /// - TamingUnlockedBy: CompanyRnD = nobody can tame a wild pegasus (ride it or feed it a carrot) until the crew
    ///   has researched Pegasus taming; Free (default since 0.6.1, her 5ia) = anyone can tame.
    /// - SaddlebagSoldBy: CompanyRnD = saddlebags are a research project (after taming) and then sold in CRD STORE,
    ///   not in the game's store; Store (default since 0.6.1) = the game's store.
    /// Both projects are always added when Company R&amp;D is installed and switched off through its API when a setting says
    /// so; the host's call is the one that counts, and Company R&amp;D sends it to everyone, so the checks below read the same
    /// on every player's game. Without Company R&amp;D: Free and Store, with one warning in the log.</summary>
    internal static class CrdResearch
    {
        const string Guid = "nine78.companyrnd";
        internal const string TamingId = "pegasus.taming", BagId = "pegasus.saddlebag";

        static Func<string, bool> isOn, researched;

        internal static void Register()
        {
            var c = Plugin.C;
            if (!Chainloader.PluginInfos.ContainsKey(Guid))
            {
                // one warning for everything that falls back (the owner's rule for optional mods)
                var falls = new System.Collections.Generic.List<string>();
                if (c.Taming.Value == TamingUnlock.CompanyRnD) falls.Add("taming is free");
                if (c.BagSale.Value == BagSale.CompanyRnD) falls.Add("saddlebags are sold in the store");
                if (c.UpgradesFrom.Value == UpgradeSale.CompanyRnD) falls.Add("the pegasus upgrades (Swift wings, Strong back, Hardy heart) are sold in the store");
                if (c.FlyBack.Value == FlyAccess.CompanyRnD || c.FlyToDoor.Value == FlyAccess.CompanyRnD) falls.Add("Ship homing and Main door homing are sold in the store");
                if (falls.Count > 0)
                    Plugin.Log.LogWarning($"Company R&D isn't installed, so {string.Join(", and ", falls)}. Set [Company R&D] TamingUnlockedBy to Free, SaddlebagSoldBy to Store, UpgradesFrom to Store and [Tame pegasi] FlyBackToShip and FlyToMainEntrance to StorePurchase to stop this message.");
                return;
            }
            try
            {
                var api = TypeFinder.Find("CompanyRnD.Api");
                AccessTools.Method(api, "AddUnlock").Invoke(null, new object[] { TamingId, "Pegasus taming",
                    "The crew learns to tame wild pegasi: ride one until it calms down, or win it over with a carrot.", new[] { "soft" }, null });
                AccessTools.Method(api, "AddItemGear", new[] { typeof(string), typeof(string), typeof(string), typeof(string[]), typeof(string[]), typeof(string), typeof(int), typeof(string) })
                    .Invoke(null, new object[] { BagId, "Saddlebag", "A saddlebag for a tame pegasus: it carries scrap for you.", new[] { "soft" }, null, "Saddlebag", c.BagPrice.Value, TamingId });
                var off = AccessTools.Method(api, "TurnOff");
                off.Invoke(null, new object[] { TamingId, c.Taming.Value != TamingUnlock.CompanyRnD });
                off.Invoke(null, new object[] { BagId, c.BagSale.Value != BagSale.CompanyRnD });
                isOn = AccessTools.MethodDelegate<Func<string, bool>>(AccessTools.Method(api, "IsOn"));
                researched = AccessTools.MethodDelegate<Func<string, bool>>(AccessTools.Method(api, "IsResearched"));
                Plugin.Log.LogInfo($"Company R&D: taming {(c.Taming.Value == TamingUnlock.CompanyRnD ? "is researched" : "is free")}, saddlebags {(c.BagSale.Value == BagSale.CompanyRnD ? "are researched and sold in CRD STORE" : "are sold in the store")} (the host's settings count)");
            }
            catch (Exception e) { isOn = researched = null; Plugin.Log.LogWarning("Couldn't add taming and saddlebags to Company R&D's research (taming is free, saddlebags are in the store): " + e.GetBaseException().Message); }
            AddUpgrades();
            AddHoming();
        }

        static bool homingAdded;

        /// <summary>Ship homing and Main door homing as research (0.6.22, the owner's pack rule: "money buys gear, scrap buys
        /// progression"): each a one-level project for the whole crew (Api.AddUnlock), paid in scrap at Company R&amp;D's bench.
        /// Always added; turned off while the host's FlyBackToShip / FlyToMainEntrance isn't CompanyRnD (HomingTurnOff), so
        /// then the store sells them (StorePurchase), they're free (On) or there's nothing (Off).</summary>
        static void AddHoming()
        {
            if (isOn == null) return;
            try
            {
                var api = TypeFinder.Find("CompanyRnD.Api");
                var add = AccessTools.Method(api, "AddUnlock");
                var section = AccessTools.Method(api, "SetSection");
                string[] effects =
                {
                    "Tame pegasi learn to fly their rider back to the ship by themselves: press the fly back key (H) while riding outdoors.",
                    "Tame pegasi learn to fly their rider to the facility's main entrance by themselves: press the fly to main entrance key (J) while riding outdoors.",
                };
                for (int i = 0; i < 2; i++)
                {
                    string id = FlyUnlocks.CrdIds[i];
                    add.Invoke(null, new object[] { id, "Pegasus " + FlyUnlocks.Names[i].ToLowerInvariant(), effects[i], new[] { "navigation", "air" }, null });
                    section?.Invoke(null, new object[] { id, "gear" });
                }
                homingAdded = true;
                HomingTurnOff();
                Plugin.Log.LogInfo($"Company R&D: Ship homing {How(Plugin.C.FlyBack.Value)}, Main door homing {How(Plugin.C.FlyToDoor.Value)} (the host's settings count)");
                string How(FlyAccess a) => a == FlyAccess.CompanyRnD ? "is research" : a == FlyAccess.StorePurchase ? "is sold in the store" : a == FlyAccess.On ? "is free" : "is off";
            }
            catch (Exception e) { homingAdded = false; Plugin.Log.LogWarning("Couldn't add Ship homing and Main door homing to Company R&D's research (they're sold in the store): " + e.GetBaseException().Message); }
        }

        /// <summary>Turns the two homing projects on or off to match this game's FlyBackToShip / FlyToMainEntrance. Only the
        /// host's call counts (Company R&amp;D sends it to everyone), so it's called at start-up and when the host changes them.</summary>
        internal static void HomingTurnOff()
        {
            if (!homingAdded) return;
            try
            {
                var off = AccessTools.Method(TypeFinder.Find("CompanyRnD.Api"), "TurnOff");
                off.Invoke(null, new object[] { FlyUnlocks.CrdIds[0], Plugin.C.FlyBack.Value != FlyAccess.CompanyRnD });
                off.Invoke(null, new object[] { FlyUnlocks.CrdIds[1], Plugin.C.FlyToDoor.Value != FlyAccess.CompanyRnD });
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't turn the homing research on or off: " + e.GetBaseException().Message); }
        }

        /// <summary>This homing project is on in Company R&amp;D on this ship (the host's setting, as Company R&amp;D sends it).</summary>
        internal static bool HomingOn(string id)
        {
            try { return homingAdded && isOn != null && isOn(id); } catch { return false; }
        }

        static bool upgradesAdded;
        static Func<string, int> level;

        /// <summary>The three pegasus upgrades (Upgrades), each its own project for the whole crew, paid in scrap at Company
        /// R&amp;D's bench like its other projects. Since 0.6.21 they have no cap (AddLevels with maxLevel 0, the owner: "the
        /// pegasus upgrades through crd should also be able to be researched infinitely, like other projects which are just
        /// number improvements"), so each level costs more scrap on Company R&amp;D's shared curve ([Balance] CostCurveBase),
        /// as its own passive projects do by default. Always added; turned off when UpgradesFrom is Store.</summary>
        static void AddUpgrades()
        {
            if (isOn == null) return;
            var c = Plugin.C;
            try
            {
                var api = TypeFinder.Find("CompanyRnD.Api");
                var levels = AccessTools.Method(api, "AddLevels", new[] { typeof(string), typeof(string), typeof(string), typeof(string[]), typeof(string[]), typeof(int), typeof(string) });
                var add = AccessTools.Method(api, "AddUnlock");
                var lv = AccessTools.Method(api, "GetLevel");
                level = lv != null ? AccessTools.MethodDelegate<Func<string, int>>(lv) : null;
                var section = AccessTools.Method(api, "SetSection");
                var off = AccessTools.Method(api, "TurnOff");
                string[][] tags = { new[] { "air", "floaty" }, new[] { "soft", "metal" }, new[] { "chemical", "soft" } };
                for (int i = 0; i < Upgrades.Count; i++)
                {
                    string id = Upgrades.CrdIds[i];
                    string name = "Pegasus " + Upgrades.Names[i].ToLowerInvariant();
                    if (levels != null && level != null) levels.Invoke(null, new object[] { id, name, Upgrades.CrdEffects[i], tags[i], null, 0, null }); // no cap
                    else add.Invoke(null, new object[] { id, name, Upgrades.Effects[i], tags[i], null }); // an old Company R&D: one level
                    section?.Invoke(null, new object[] { id, i == (int)Upgrades.Kind.Health ? "defense" : "gear" });
                    off.Invoke(null, new object[] { id, c.UpgradesFrom.Value != UpgradeSale.CompanyRnD });
                }
                upgradesAdded = true;
                Plugin.Log.LogInfo($"Company R&D: the pegasus upgrades {(c.UpgradesFrom.Value == UpgradeSale.CompanyRnD ? "are research projects" : "are sold in the store")} (the host's setting counts)");
            }
            catch (Exception e) { upgradesAdded = false; Plugin.Log.LogWarning("Couldn't add the pegasus upgrades to Company R&D's research (they're sold in the store): " + e.GetBaseException().Message); }
        }

        /// <summary>This upgrade is a Company R&amp;D project on this ship (the host's setting, as Company R&amp;D sends it).</summary>
        internal static bool UpgradeOn(string id)
        {
            try { return upgradesAdded && isOn != null && isOn(id); } catch { return false; }
        }

        internal static bool Researched(string id)
        {
            try { return researched != null && researched(id); } catch { return false; }
        }

        /// <summary>How far the crew has researched it: 0 = not yet, 1 = unlocked, then one more per level.</summary>
        internal static int Level(string id)
        {
            try { return level != null ? Math.Max(0, level(id)) : Researched(id) ? 1 : 0; } catch { return 0; }
        }

        /// <summary>Taming needs research the crew hasn't done yet (the host's setting).</summary>
        internal static bool TamingLocked
        {
            get { try { return isOn != null && isOn(TamingId) && !researched(TamingId); } catch { return false; } }
        }

        /// <summary>Saddlebags come from Company R&amp;D, not the game's store (the host's setting).</summary>
        internal static bool BagFromCrd
        {
            get { try { return isOn != null && isOn(BagId); } catch { return false; } }
        }

    }

    /// <summary>While saddlebags come from Company R&amp;D, the game's store doesn't sell them: LethalLib takes them off (its
    /// RemoveShopItem drops the BUY and INFO words, and its store page skips them). LethalLib puts them back whenever a
    /// lobby's terminal starts, so this looks every 2 s for a terminal it hasn't done yet.</summary>
    internal class CrdWatch : MonoBehaviour
    {
        Terminal doneOn;
        float wait;

        void Update()
        {
            if ((wait -= Time.unscaledDeltaTime) > 0f) return;
            wait = 2f;
            if (StartOfRound.Instance == null || Saddlebag.Item == null || !CrdResearch.BagFromCrd) return;
            var term = FindObjectOfType<Terminal>();
            if (term == null || term == doneOn) return;
            doneOn = term;
            try { Items.RemoveShopItem(Saddlebag.Item); Plugin.Log.LogInfo("Saddlebags taken off the game's store: research them with Company R&D"); }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't take saddlebags off the game's store: " + e.GetBaseException().Message); }
        }
    }
}
