using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>Hand-made coats other mods add through the Api. Their numbers are below 0 (made-up coats are above), worked
    /// out from the id, so they're the same in every game. A saved number whose mod is missing wears a made-up coat instead.
    /// Coat.PureBlack and Coat.PureWhite are below 0 too, but lower than any number worked out here.</summary>
    internal static class CustomCoats
    {
        internal class Custom { public string Id; public int Number; public Texture2D Body; public Color Plain, Wings; public float Weight; }
        internal static readonly Dictionary<int, Custom> All = new Dictionary<int, Custom>();

        internal static int NumberOf(string id)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("A coat needs an id");
            unchecked
            {
                uint h = 2166136261;
                foreach (char c in id) { h ^= c; h *= 16777619; }
                return -(int)(h % 2000000000u) - 1;
            }
        }

        internal static int Add(string id, Texture2D body, Color wings, float weight)
        {
            if (body == null) throw new ArgumentException("A coat needs a body texture");
            int n = NumberOf(id);
            if (All.TryGetValue(n, out var was) && was.Id != id) throw new ArgumentException($"Coat ids {id} and {was.Id} give the same number: rename one");
            var tex = body;
            if (!body.isReadable) // copied once, so the average colour can be read
            {
                var rt = RenderTexture.GetTemporary(body.width, body.height, 0, RenderTextureFormat.ARGB32);
                Graphics.Blit(body, rt);
                var old = RenderTexture.active; RenderTexture.active = rt;
                tex = new Texture2D(body.width, body.height, TextureFormat.RGB24, true) { name = "PegasusCoat_" + id, hideFlags = HideFlags.HideAndDontSave };
                tex.ReadPixels(new Rect(0, 0, body.width, body.height), 0, 0); tex.Apply(true);
                RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt);
            }
            var px = tex.GetPixels32(Mathf.Min(tex.mipmapCount - 1, 4));
            float r = 0, g = 0, b = 0;
            foreach (var c in px) { r += c.r; g += c.g; b += c.b; }
            float k = 255f * Mathf.Max(1, px.Length);
            All[n] = new Custom { Id = id, Number = n, Body = tex, Plain = new Color(r / k, g / k, b / k), Wings = wings, Weight = Mathf.Max(0f, weight) };
            Plugin.Log.LogInfo($"Coat added: {id} (number {n})");
            return n;
        }

        /// <summary>For a wild one: a hand-made coat by weight (the made-up ones together weigh 1), or the made-up one it has.</summary>
        internal static int PickWild(int madeUp)
        {
            float total = 1f + All.Values.Sum(c => c.Weight);
            float roll = UnityEngine.Random.value * total;
            if (roll < 1f) return madeUp;
            roll -= 1f;
            foreach (var c in All.Values.OrderBy(c => c.Number)) { if (roll < c.Weight) return c.Number; roll -= c.Weight; }
            return madeUp;
        }

        internal static Texture2D Template(int number)
        {
            if (number <= 0) number = 1;
            var tex = new Texture2D(CoatMap.Size, CoatMap.Size, TextureFormat.RGB24, true) { name = "PegasusCoatTemplate" + number };
            tex.SetPixelData(Model.PaintNow(number), 0);
            tex.Apply(true);
            return tex;
        }
    }
}
