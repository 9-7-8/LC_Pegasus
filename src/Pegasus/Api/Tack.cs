using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>Tack other mods add through the Api: what each kind looks like, where it hangs, and what it changes.</summary>
    internal static class Tack
    {
        internal class Kind { public string Id; public Func<GameObject> Make; public TackPlace Place; public Vector3 Offset; public float Speed, Stamina; }
        internal static readonly Dictionary<string, Kind> Kinds = new Dictionary<string, Kind>();

        internal static void Add(string id, Func<GameObject> make, TackPlace place, Vector3 offset, float speed, float stamina)
        {
            if (string.IsNullOrEmpty(id) || make == null) throw new ArgumentException("Tack needs an id and something to build");
            Kinds[id] = new Kind { Id = id, Make = make, Place = place, Offset = offset, Speed = Mathf.Max(0.05f, speed), Stamina = Mathf.Max(0.05f, stamina) };
            Plugin.Log.LogInfo($"Tack added: {id} ({place})");
        }

        internal static bool Set(Pegasus p, string id, bool on)
        {
            if (!Net.IsHost || p == null || p.Data == null || p.Dead || string.IsNullOrEmpty(id)) return false;
            var list = p.Data.Tack ?? (p.Data.Tack = new List<string>());
            if (on == list.Contains(id)) return true;
            if (on) list.Add(id); else list.Remove(id);
            Net.SendInfo(p);
            return true;
        }

        /// <summary>What its tack does to its top speed and how long it can fly. Tack whose mod isn't here does nothing.</summary>
        internal static float Speed(Pegasus p) => Mul(p, k => k.Speed);
        internal static float Stamina(Pegasus p) => Mul(p, k => k.Stamina);
        static float Mul(Pegasus p, Func<Kind, float> f)
        {
            float m = 1f;
            if (p?.Data?.Tack != null) foreach (var id in p.Data.Tack) if (Kinds.TryGetValue(id, out var k)) m *= f(k);
            return m;
        }

        /// <summary>A short key for which tack is on, so models only rebuild when it changes.</summary>
        internal static string Key(List<string> tack) => tack == null || tack.Count == 0 ? "" : string.Join("|", tack.Where(Kinds.ContainsKey));

        // ---------------- where it hangs ----------------
        static Dictionary<TackPlace, Vector3> places;

        /// <summary>Each place in the resting pose (before Model.Scale), found once from the body's own shape.</summary>
        internal static Vector3 PlaceAt(TackPlace place)
        {
            if (places == null) places = Model.TackPlaces();
            return places.TryGetValue(place, out var at) ? at : Vector3.zero;
        }
    }
}
