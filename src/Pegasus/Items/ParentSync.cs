using System;
using System.Linq;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>Our network items leave parenting to the game, like the game's own items (queue 5gj, 2026-12-07): each player's
    /// game parents an item itself (ship, hand, scrap container), so Netcode must not sync parents. With it on, a player's
    /// pick-up could log "Only the server can reparent NetworkObjects" (Crew Expendable's two-player run, 2026-12-07).</summary>
    internal static class ParentSync
    {
        internal static void Off(GameObject prefab)
        {
#if DEBUG // negative control for the two-player items check: leaves it on, as before 5gj
            if (Environment.GetCommandLineArgs().Any(a => a.Equals("--pegasus-keep-parent-sync", StringComparison.OrdinalIgnoreCase))) return;
#endif
            var no = prefab != null ? prefab.GetComponent<Unity.Netcode.NetworkObject>() : null;
            if (no != null) no.AutoObjectParentSync = false;
        }
    }
}
