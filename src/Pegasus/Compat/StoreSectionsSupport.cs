using System;
using System.Linq;
using BepInEx.Bootstrap;
using HarmonyLib;

namespace PegasusMod
{
    /// <summary>Store Sections (soft dependency, 0.2.0 or later): everything Pegasus sells is in its own PEGASUS section of the
    /// store page, after the built-in ones. The saddlebag, the carrot, the hay line, the homing lines, the upgrade lines, and the jar and figurine if a store lists them. Without Store Sections nothing changes.</summary>
    internal static class StoreSectionsSupport
    {
        internal const string Guid = "nine78.storesections", Section = "PEGASUS";
        internal const string HayLine = "Hay (fills the haynet)";

        internal static void Register()
        {
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            try
            {
                var api = TypeFinder.Find("StoreSectionsMod.Api");
                var add = AccessTools.Method(api, "AddSection", new[] { typeof(string), typeof(string), typeof(int) });
                var set = AccessTools.Method(api, "SetSection", new[] { typeof(string), typeof(string) });
                if (add == null || set == null) { Plugin.Log.LogInfo("Store Sections is older than 0.2.0: Pegasus's goods stay in its usual sections"); return; }
                add.Invoke(null, new object[] { Section, Section, 610 }); // after FUN, before Silver Bars (620)
                // not the old jar (never for sale) or the figurine (not sold)
                foreach (var name in new[] { "Saddlebag", "Carrot", HayLine }.Concat(FlyUnlocks.Lines).Concat(Upgrades.Lines)) set.Invoke(null, new object[] { name, Section });
            }
            catch (Exception e) { Plugin.Log.LogWarning("Couldn't give Pegasus its Store Sections section: " + e.Message); }
        }
    }
}
