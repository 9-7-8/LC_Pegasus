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
                if (c.Taming.Value == TamingUnlock.CompanyRnD || c.BagSale.Value == BagSale.CompanyRnD)
                    Plugin.Log.LogWarning("Company R&D isn't installed, so taming is free and saddlebags are sold in the store. Set [Company R&D] TamingUnlockedBy to Free and SaddlebagSoldBy to Store to stop this message.");
                return;
            }
            try
            {
                var api = AccessTools.TypeByName("CompanyRnD.Api");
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
