using System;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using HarmonyLib;
using Newtonsoft.Json;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>One pegasus's details. These are kept when it's in its jar, and saved.</summary>
    internal class PegData
    {
        public int Id;          // the jar saves only this
        public string Name;
        public int Coat;        // all its colours come from this (see Coat.cs), so it must never change
        public float Stamina = 1f;
        public bool Stays;      // it's waiting outdoors at the Company (see CompanyStay)
        public bool Kept;       // it's in a jar that Company R&D is keeping at the Company
        public float X, Y, Z, Yaw; // where it's waiting
    }

    /// <summary>The host's list of every pegasus that's in a jar or outdoors.</summary>
    internal static class Store
    {
        const string Key = "Pegasus_Pegasi", NextKey = "Pegasus_NextId";
        internal static readonly Dictionary<int, PegData> All = new Dictionary<int, PegData>();
        static int next = 1;
        static readonly string[] names = { "Nimbus", "Clover", "Juniper", "Thistle", "Comet", "Marzipan", "Biscuit", "Zephyr", "Pudding", "Cirrus", "Bramble", "Moth", "Figgy", "Halo", "Sorrel", "Dandelion", "Mistral", "Waffles", "Aster", "Teacup" };

        internal static PegData New(int id = 0)
        {
            if (id <= 0) { while (All.ContainsKey(next)) next++; id = next++; }
            var free = names.Where(n => All.Values.All(d => d.Name != n)).ToArray();
            var pick = free.Length > 0 ? free : names;
            return All[id] = new PegData { Id = id, Name = pick[UnityEngine.Random.Range(0, pick.Length)], Coat = UnityEngine.Random.Range(1, int.MaxValue) };
        }

        internal static PegData Get(int id) => All.TryGetValue(id, out var d) ? d : New(id);

        /// <summary>For tests: what's saved right now, as text.</summary>
        internal static string OnDisk() { var f = GameNetworkManager.Instance.currentSaveFileName; return ES3.KeyExists(Key, f) ? ES3.Load<string>(Key, f) : ""; }

        internal static void Load()
        {
            All.Clear(); next = 1;
            try
            {
                var file = GameNetworkManager.Instance.currentSaveFileName;
                next = Mathf.Max(1, ES3.Load(NextKey, file, 1));
                if (ES3.KeyExists(Key, file))
                    foreach (var d in JsonConvert.DeserializeObject<List<PegData>>(ES3.Load<string>(Key, file)) ?? new List<PegData>()) All[d.Id] = d;
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't load the saved pegasi: {e.Message}"); }
        }

        internal static void Save()
        {
            try
            {
                var file = GameNetworkManager.Instance.currentSaveFileName;
                ES3.Save(Key, JsonConvert.SerializeObject(All.Values.ToList()), file);
                ES3.Save(NextKey, next, file);
            }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't save the pegasi: {e.Message}"); }
        }
    }

    /// <summary>Messages between the host and the other players.</summary>
    internal static class Net
    {
        class Msg { public string What; public ulong Id, Other; public int Rider = -1, Peg; public PegData Data; }
        const string MAct = "Pegasus.Act", MInfo = "Pegasus.Info", MJar = "Pegasus.Jar", MState = "Pegasus.State", MAway = "Pegasus.Away";

        static NetworkManager NM => NetworkManager.Singleton;
        internal static bool IsHost => NM != null && NM.IsServer;

        internal static T Find<T>(ulong id) where T : Component =>
            NM?.SpawnManager != null && NM.SpawnManager.SpawnedObjects.TryGetValue(id, out var no) && no != null ? no.GetComponent<T>() : null;

        internal static void Init()
        {
            var cm = NM?.CustomMessagingManager;
            if (cm == null) return;
            foreach (var n in new[] { MAct, MInfo, MJar, MState, MAway }) cm.UnregisterNamedMessageHandler(n);
            cm.RegisterNamedMessageHandler(MAct, (who, r) =>
            {
                if (!IsHost) return;
                var m = Read(r);
                if (m != null) Do(m, who);
            });
            cm.RegisterNamedMessageHandler(MInfo, (who, r) =>
            {
                if (IsHost || who != NetworkManager.ServerClientId) return;
                var m = Read(r); var p = m == null ? null : Find<Pegasus>(m.Id);
                if (p == null) return; // not here yet: it asks once it is
                p.Known = true; p.Data = m.Data; p.SetRider(m.Rider);
            });
            cm.RegisterNamedMessageHandler(MJar, (who, r) =>
            {
                if (IsHost || who != NetworkManager.ServerClientId) return;
                var m = Read(r);
                if (m != null) Find<Jar>(m.Id)?.Set(m.Peg, m.Data);
            });
            cm.RegisterNamedMessageHandler(MAway, (who, r) => { if (!IsHost && who == NetworkManager.ServerClientId) SayPutAway(); });
            cm.RegisterNamedMessageHandler(MState, (who, r) =>
            {
                r.ReadValueSafe(out ulong id); r.ReadValueSafe(out Vector3 pos); r.ReadValueSafe(out Vector3 vel);
                r.ReadValueSafe(out float yaw); r.ReadValueSafe(out bool air); r.ReadValueSafe(out float stamina);
                var p = Find<Pegasus>(id);
                if (p == null) return;
                if (IsHost)
                {
                    // Only its rider can move it
                    if (p.Rider < 0 || p.RiderPlayer == null || p.RiderPlayer.actualClientId != who) return;
                }
                else if (who != NetworkManager.ServerClientId || p.Rider >= 0 && p.RiderPlayer == Pegasus.Local) return;
                if (Bad(pos) || Bad(vel) || float.IsNaN(yaw) || float.IsNaN(stamina)) return;
                p.Heard(pos, vel, yaw, air, Mathf.Clamp01(stamina));
                if (IsHost) ToOthers(p, who);
            });
        }

        static bool Bad(Vector3 v) => float.IsNaN(v.x + v.y + v.z) || float.IsInfinity(v.x + v.y + v.z);

        static Msg Read(FastBufferReader r)
        {
            try { r.ReadValueSafe(out string s); return JsonConvert.DeserializeObject<Msg>(s); }
            catch (Exception e) { Plugin.Log.LogWarning($"Couldn't read a message: {e.Message}"); return null; }
        }

        static void Send(string name, Msg m, ulong to)
        {
            if (NM?.CustomMessagingManager == null) return;
            var s = JsonConvert.SerializeObject(m);
            using (var w = new FastBufferWriter(s.Length * 2 + 16, Allocator.Temp))
            {
                w.WriteValueSafe(s);
                NM.CustomMessagingManager.SendNamedMessage(name, to, w, NetworkDelivery.ReliableSequenced);
            }
        }

        static IEnumerable<ulong> Others => NM.ConnectedClientsIds.Where(c => c != NM.LocalClientId);

        /// <summary>Asks the host to do something. Id is the pegasus or jar, and other is the pegasus to put in a jar.</summary>
        internal static void Act(string what, ulong id, ulong other = 0)
        {
            var m = new Msg { What = what, Id = id, Other = other };
            if (IsHost) Do(m, NM.LocalClientId); else Send(MAct, m, NetworkManager.ServerClientId);
        }

        internal static void SendInfo(Pegasus p) { foreach (var c in Others.ToList()) SendInfo(p, c); }
        static void SendInfo(Pegasus p, ulong to) => Send(MInfo, new Msg { Id = p.Id, Rider = p.Rider, Data = p.Data }, to);

        internal static void SendJar(Jar j) { foreach (var c in Others.ToList()) SendJar(j, c); }
        static void SendJar(Jar j, ulong to) => Send(MJar, new Msg { Id = j.NetworkObjectId, Peg = j.Peg, Data = j.Peg > 0 ? Store.Get(j.Peg) : null }, to);

        internal static void SendState(Pegasus p)
        {
            if (NM?.CustomMessagingManager == null) return;
            if (IsHost) ToOthers(p, NM.LocalClientId);
            else using (var w = State(p)) NM.CustomMessagingManager.SendNamedMessage(MState, NetworkManager.ServerClientId, w, NetworkDelivery.UnreliableSequenced);
        }

        static void ToOthers(Pegasus p, ulong except)
        {
            foreach (var c in Others.ToList())
                if (c != except)
                    using (var w = State(p)) NM.CustomMessagingManager.SendNamedMessage(MState, c, w, NetworkDelivery.UnreliableSequenced);
        }

        static FastBufferWriter State(Pegasus p)
        {
            var w = new FastBufferWriter(64, Allocator.Temp);
            w.WriteValueSafe(p.Id); w.WriteValueSafe(p.Where); w.WriteValueSafe(p.Vel);
            w.WriteValueSafe(p.Yaw); w.WriteValueSafe(p.Air); w.WriteValueSafe(p.Stamina);
            return w;
        }

        // ---------------- what the host does ----------------
        static void Do(Msg m, ulong who)
        {
            var player = StartOfRound.Instance.allPlayerScripts.FirstOrDefault(x => x.isPlayerControlled && x.actualClientId == who);
            var p = Find<Pegasus>(m.Id);
            var jar = Find<Jar>(m.Id);
            switch (m.What)
            {
                case "ask": if (p != null && p.Known) SendInfo(p, who); break;
                case "askjar": if (jar != null && jar.Peg != 0) SendJar(jar, who); break;
                case "ride":
                    if (p == null || player == null || !Riding.CanMount(player, p) || Vector3.Distance(player.transform.position, p.transform.position) > 8f) break;
                    p.SetRider((int)player.playerClientId); SendInfo(p);
                    break;
                case "off":
                    if (p != null && p.Rider >= 0 && player != null && p.RiderPlayer == player) { p.SetRider(-1); }
                    if (p != null) SendInfo(p);
                    break;
                case "open": if (jar != null && player != null) Open(jar, player); break;
                case "close": if (jar != null && player != null) Close(jar, Find<Pegasus>(m.Other), player); break;
            }
        }

        static void Open(Jar jar, PlayerControllerB player)
        {
            if (jar.Peg <= 0 || !Jar.CanOpen(player) || Vector3.Distance(jar.transform.position, player.transform.position) > 8f) return;
            var ahead = Quaternion.Euler(0f, player.transform.eulerAngles.y, 0f) * Vector3.forward;
            var at = player.transform.position + ahead * 2.5f;
            if (Physics.Linecast(player.transform.position + Vector3.up * 1.4f, at + Vector3.up * 1.4f, StartOfRound.Instance.collidersAndRoomMaskAndDefault, QueryTriggerInteraction.Ignore)
                || !Pegasus.Ground(at, 1.5f, 3f, out var hit)) { at = player.transform.position; Pegasus.Ground(at, 1f, 3f, out hit); }
            if (hit.collider != null) at.y = hit.point.y;
            LetOut(Store.Get(jar.Peg), at, player.transform.eulerAngles.y, jar);
            jar.isInFactory = false; // the game marks new items as indoors until they're picked up, and this one is being opened outdoors
            jar.Set(-1, null); SendJar(jar);
        }

        /// <summary>Host: puts this pegasus outdoors here. This is its jar, if it has one.</summary>
        internal static Pegasus LetOut(PegData data, Vector3 at, float yaw, Jar jar)
        {
            var go = Object.Instantiate(Pegasus.Prefab, at, Quaternion.Euler(0f, yaw, 0f));
            var p = go.GetComponent<Pegasus>();
            p.Data = data; p.Stamina = data.Stamina; p.Yaw = yaw; p.Home = at;
            data.Stays = data.Kept = false;
            if (jar != null) { p.JarId = jar.NetworkObjectId; jar.HomeOf = data.Id; }
            p.Mind.Start(at);
            go.GetComponent<NetworkObject>().Spawn(true);
            return p;
        }

        static void Close(Jar jar, Pegasus p, PlayerControllerB player)
        {
            if (jar.Peg > 0 || p == null || p.Rider >= 0 || p.Data == null || Vector3.Distance(p.transform.position, player.transform.position) > Jar.Reach + 3f) return;
            PutIn(jar, p);
        }

        /// <summary>Host: this pegasus goes into this jar.</summary>
        static void PutIn(Jar jar, Pegasus p)
        {
            p.Data.Stamina = p.Stamina; p.Data.Stays = p.Data.Kept = false;
            foreach (var j in Object.FindObjectsOfType<Jar>()) if (j == jar || j.HomeOf == p.Data.Id) j.HomeOf = 0;
            jar.Set(p.Data.Id, p.Data); SendJar(jar);
            p.Net_.Despawn(true);
        }

        static void SayPutAway() => Hud.Say("Put away in an empty jar on the ship");

        /// <summary>Host, as the ship leaves, if the setting is on: pegasi that are still outdoors go into empty jars in the
        /// ship, which the game will keep. Each one's own jar comes first. Then the ones nearest the ship get any other
        /// empty jars, and jars that are home to another pegasus are used last. Returns how many were put away.</summary>
        internal static int PutAway()
        {
            if (!IsHost || !Plugin.C.PutAway.Value || CompanyStay.Here) return 0;
            var jars = Object.FindObjectsOfType<Jar>().Where(j => j.Peg == -1 && j.IsSpawned && j.isInShipRoom && !j.deactivated).ToList();
            var ship = StartOfRound.Instance.elevatorTransform.position;
            int done = 0;
            foreach (var p in Pegasus.All.Where(p => p != null && p.Data != null && p.Net_ != null && p.Net_.IsSpawned)
                .OrderByDescending(p => jars.Any(j => j.HomeOf == p.Data.Id)).ThenBy(p => Vector3.Distance(p.transform.position, ship)).ToList())
            {
                var jar = jars.FirstOrDefault(j => j.HomeOf == p.Data.Id) ?? jars.OrderBy(j => j.HomeOf == 0 ? 0 : 1).FirstOrDefault();
                if (jar == null) break;
                jars.Remove(jar);
                if (p.Rider >= 0) { p.SetRider(-1); SendInfo(p); }
                PutIn(jar, p);
                Plugin.Log.LogInfo($"{p.Data.Name} was put away as the ship left");
                done++;
            }
            if (done > 0)
            {
                SayPutAway();
                foreach (var c in Others.ToList())
                    using (var w = new FastBufferWriter(4, Allocator.Temp)) { w.WriteValueSafe(done); NM.CustomMessagingManager.SendNamedMessage(MAway, c, w, NetworkDelivery.ReliableSequenced); }
            }
            return done;
        }

        /// <summary>Host: every pegasus still outdoors is left behind, for good unless this is somewhere that keeps them.</summary>
        internal static void LeaveBehind()
        {
            if (!IsHost) return;
            PutAway();
            bool keeps = CompanyStay.Here;
            if (keeps) CompanyStay.Remember();
            foreach (var p in Pegasus.All.ToList())
            {
                // One that's just gone into a jar is still in this list until the end of the frame. It must keep its details
                if (p == null || p.Net_ == null || !p.Net_.IsSpawned) continue;
                Plugin.Log.LogInfo($"{p.Data?.Name} {(keeps ? "is staying at the Company" : "was left behind")}");
                if (p.Rider >= 0) { p.SetRider(-1); SendInfo(p); }
                if (p.Data != null && !keeps) Store.All.Remove(p.Data.Id);
                p.Net_.Despawn(true);
            }
        }
    }

    [HarmonyPatch]
    internal static class RoundPatches
    {
        [HarmonyPatch(typeof(StartOfRound), "Awake"), HarmonyPrefix]
        static void Early() { Pegasus.All.Clear(); if (Net.IsHost) Store.Load(); } // before the ship's items load

        [HarmonyPatch(typeof(StartOfRound), "Start"), HarmonyPostfix]
        static void Begin() { Net.Init(); Jar.Borrow(); }

        [HarmonyPatch(typeof(StartOfRound), "OnShipLandedMiscEvents"), HarmonyPostfix]
        static void Landed() => Area.Work();

        [HarmonyPatch(typeof(StartOfRound), "ShipHasLeft"), HarmonyPostfix]
        static void Left() => Net.LeaveBehind();

        /// <summary>Before the game clears what was left outside, so the jars are still there to look at.</summary>
        [HarmonyPatch(typeof(RoundManager), "DespawnPropsAtEndOfRound"), HarmonyPrefix]
        static void Cleared() => Net.LeaveBehind();

        [HarmonyPatch(typeof(GameNetworkManager), "SaveGame"), HarmonyPrefix]
        static void Saving()
        {
            if (!Net.IsHost || StartOfRound.Instance == null) return;
            // The game only saves the ship's items in orbit, and Company R&D only saves its stored items then too. Saving during a
            // visit could put pegasi out of step with their jars. After a crash, or quitting, they all go back to the last save.
            if (!StartOfRound.Instance.inShipPhase) return;
            // Only pegasi in a jar on the ship, or kept at the Company, can still exist now
            var jarred = Object.FindObjectsOfType<Jar>().Where(j => j.Peg > 0).Select(j => j.Peg).ToList();
            foreach (var d in Store.All.Values.ToList())
                if (jarred.Contains(d.Id)) d.Stays = d.Kept = false;
                else if (!d.Stays && !d.Kept) Store.All.Remove(d.Id);
            Store.Save();
        }
    }
}
