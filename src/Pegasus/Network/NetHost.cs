using System;
using System.Linq;
using GameNetcodeStuff;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>What the host does when asked, and what happens to pegasi as the ship leaves.</summary>
    internal static partial class Net
    {
        static void Do(Msg m, ulong who)
        {
            // a hit can kill its rider before we hear about it, so dead players count too
            var player = StartOfRound.Instance.allPlayerScripts.FirstOrDefault(x => (x.isPlayerControlled || x.isPlayerDead) && x.actualClientId == who);
            var p = Find<Pegasus>(m.Id);
            var fig = Find<Figurine>(m.Id);
            switch (m.What)
            {
                case "ask": if (p != null && p.Known) { SendInfoTo(p, who); SendHay(who); } break;
                case "askjar": if (fig != null && fig.Peg > 0) { SendFigurine(fig, who); SendHay(who); } break;
                case "askhay": SendHay(who); SendFly(who); SendUpgrades(who); break; // a player who has just joined: is the haynet up? And the fly settings (0.6.19) and upgrades (0.6.20)
                case "ride":
                    if (p == null || player == null || !Riding.CanMount(player, p) || Vector3.Distance(player.transform.position, p.transform.position) > 8f) break;
                    if (p.Data.Wild && CrdResearch.TamingLocked) break; // 5hs: taming needs Company R&D research first
                    if (p.Data.Wild) { Wild.JumpedOn(p, player, UnityEngine.Random.value); break; }
                    p.SetRider((int)player.playerClientId); SendInfo(p);
                    break;
                case "bail": if (p != null && player != null && p.RiderPlayer == player && Wild.CanBail(p)) Wild.OffInTheAir(p, false); break;
                case "thrown": if (p != null && player != null && p.RiderPlayer == player && p.Break == Breaking.Throws) Wild.OffInTheAir(p, true); break;
                case "hurt":
                    // the hit may have killed them, so they may not be riding it any more
                    if (p == null || player == null) break;
                    int n = (int)player.playerClientId;
                    if (p.Rider == n || p.LastRider == n && Time.time < p.LastRiderAt + 3f) Care.Hurt(p, Math.Min(m.Other, 100UL) / 100f);
                    break;
                case "load": if (p != null) Cargo.Load(p, Find<GrabbableObject>(m.Other), player); break;
                case "takeout": if (p != null) Cargo.TakeOut(p, player); break;
                case "unload": if (p != null) Cargo.Unload(p, player); break;
                case "fit":
                    Goods.Spend(Find<Saddlebag>(m.Other), p, player, () =>
                    {
                        if (p.Data.Wild || p.Dying || p.Data.Bags >= Cargo.MostBags) return false;
                        p.Data.Bags++; return true;
                    });
                    break;
                case "feed":
                    Goods.Spend(Find<Carrot>(m.Other), p, player, () =>
                    {
                        if (p.Data.Wild && CrdResearch.TamingLocked) return false;
                        if (p.Data.Wild) { Wild.Tame(p); if (p.Rider < 0) p.Mind.Settle(p); return true; }
                        if (p.Data.Food >= 0.995f) return false;
                        p.Data.Food = Mathf.Clamp01(p.Data.Food + Plugin.C.CarrotFood.Value / 100f); return true;
                    });
                    break;
                case "hay": if (player != null) Haynet.Buy(); break;
                case "upgbuy": if (player != null && m.Id < Upgrades.Count) Upgrades.Buy((Upgrades.Kind)(int)m.Id); break;
                case "flybuy": if (player != null && m.Id <= 1) FlyUnlocks.Buy((FlyUnlocks.Trip)(int)m.Id); break;
                case "off":
                    if (p != null && p.Rider >= 0 && player != null && p.RiderPlayer == player) { p.SetRider(-1); }
                    if (p != null) SendInfo(p);
                    break;
                case "whistle": if (player != null) Whistle(player); break;
            }
        }

        /// <summary>Host: puts this pegasus outdoors (or in the ship) here, and that's where it stays.</summary>
        internal static Pegasus LetOut(PegData data, Vector3 at, float yaw)
        {
            var go = Object.Instantiate(Pegasus.Prefab, at, Quaternion.Euler(0f, yaw, 0f));
            var p = go.GetComponent<Pegasus>();
            p.Data = data; p.Stamina = data.Stamina; p.Yaw = yaw; p.Home = at;
            data.Stays = data.Kept = false;
            p.Mind.Start(at);
            go.GetComponent<NetworkObject>().Spawn(true);
            return p;
        }

        internal const float WhistleEvery = 2f;

        /// <summary>Host: this player whistled (her ask, 2026-12-06: "a whistle come to me key"). Every tame pegasus that can hear
        /// it comes to them, and then stays there. Everyone nearby hears the whistle. Returns how many are coming.</summary>
        internal static int Whistle(PlayerControllerB player)
        {
            if (player.isPlayerDead || player.isInsideFactory || !StartOfRound.Instance.shipHasLanded) return 0;
            WhistleSound(player);
            var to = player.transform.position;
            int n = 0;
            foreach (var p in Pegasus.All.ToList())
            {
                if (p == null || p.Data == null || p.Data.Wild || p.Dead || p.Dying || p.Rider >= 0 || p.Net_ == null || !p.Net_.IsSpawned) continue;
                if (Vector3.Distance(p.transform.position, to) > Plugin.C.WhistleRange.Value) continue;
                p.Mind.Come(p, player);
                n++;
            }
            Plugin.Log.LogInfo($"{player.playerUsername} whistled: {n} pegasi coming");
            return n;
        }

        /// <summary>Host: some tame pegasi that were outdoors are figurines in the ship now. Everyone is told.</summary>
        internal static void SayFigurines(int n)
        {
            SayAway(n);
            foreach (var c in Others.ToList())
                using (var w = new FastBufferWriter(4, Allocator.Temp)) { w.WriteValueSafe(n); NM.CustomMessagingManager.SendNamedMessage(MAway, c, w, NetworkDelivery.ReliableSequenced); }
        }

        internal static void SayAway(int n) => Hud.Say(n == 1 ? "Your pegasus is a figurine in the ship until it lands" : "Your pegasi are figurines in the ship until it lands");

        /// <summary>Host: every pegasus still outdoors is left behind, for good unless this is somewhere that keeps them.</summary>
        internal static void LeaveBehind()
        {
            if (!IsHost) return;
            bool keeps = CompanyStay.Here;
            if (keeps) CompanyStay.Remember();
            foreach (var p in Pegasus.All.ToList())
            {
                // One that's just become a figurine is still in this list until the end of the frame. It must keep its details
                if (p == null || p.Net_ == null || !p.Net_.IsSpawned) continue;
                Plugin.Log.LogInfo($"{p.Data?.Name} {(keeps ? "is staying at the Company" : "was left behind")}");
                if (p.Rider >= 0) { p.SetRider(-1); SendInfo(p); }
                Cargo.DropAll(p);
                if (p.Data != null && !keeps) Store.All.Remove(p.Data.Id);
                p.Net_.Despawn(true);
            }
        }
    }
}
