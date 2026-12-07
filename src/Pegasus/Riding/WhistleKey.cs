using UnityEngine;
using UnityEngine.InputSystem;

namespace PegasusMod
{
    /// <summary>The whistle (her ask, 2026-12-06: "we need a whistle come to me key for pegasus"). The local player presses
    /// WhistleKey (K by default) outdoors or in the ship, and the host calls every tame pegasus that can hear it (Net.Whistle).</summary>
    internal static class WhistleKey
    {
        static float next;

        /// <summary>The local player, every frame (from Hud).</summary>
        internal static void Tick()
        {
            var me = Pegasus.Local;
            var k = Plugin.C.WhistleKey.Value;
            if (me == null || k == Key.None || Keyboard.current == null || !Keyboard.current[k].wasPressedThisFrame) return;
            if (me.isPlayerDead || Riding.Busy(me) || Pegasus.RiddenBy(me) != null || Time.time < next) return;
            Use(me);
        }

        internal static void Use(GameNetcodeStuff.PlayerControllerB me)
        {
            next = Time.time + Net.WhistleEvery;
            if (me.isInsideFactory) { Hud.Say("Your pegasus can't hear you in here"); return; }
            if (!StartOfRound.Instance.shipHasLanded || StartOfRound.Instance.inShipPhase) return;
            Net.Act("whistle", 0);
        }
    }
}
