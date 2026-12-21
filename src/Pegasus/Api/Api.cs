using System;
using System.Collections.Generic;
using System.Linq;
using GameNetcodeStuff;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>
    /// Pegasus's public API, for other mods to build on (new coats, tack, names, wild pegasi). Add a soft or hard BepInDependency
    /// on "nine78.pegasusinajar" and call these from your plugin's Awake (registering) or during play (everything else).
    /// Stability: best effort. It's documented and kept working where it can be, but it may change before Pegasus 1.0;
    /// check <see cref="Version"/>. Every player needs the mod that registers a coat or tack, or they see the fallback
    /// (a coat of the game's own, no tack). Saves keep the ids, so taking a mod out and putting it back keeps its things.
    /// </summary>
    public static class Api
    {
        /// <summary>Goes up by one whenever something here changes in a way that could break a caller.</summary>
        public const int Version = 1;

        // ---------------- coats ----------------
        /// <summary>
        /// Adds a hand-made coat. <paramref name="body"/> is painted on the body with the same layout as the mod's own coats
        /// (<see cref="CoatTemplate"/> gives you one to paint over); it must be readable or it's copied once. <paramref name="wings"/>
        /// tints the wings. <paramref name="wildWeight"/>: how often wild pegasi get it, where all the made-up coats together
        /// weigh 1 (0 = never wild; you can still give it with <see cref="SetCoat"/>). Returns the coat's number, the same in
        /// every game for this id. Call it before anyone joins a lobby.
        /// </summary>
        public static int AddCoat(string id, Texture2D body, Color wings, float wildWeight = 0.1f) => CustomCoats.Add(id, body, wings, wildWeight);

        /// <summary>The coat numbers of pure black and pure white (since 0.6.13), for <see cref="SetCoat"/> or <see cref="SpawnWild"/>.</summary>
        public const int PureBlackCoat = Coat.PureBlack, PureWhiteCoat = Coat.PureWhite;

        /// <summary>The number a coat id is saved as (whether or not it's registered right now).</summary>
        public static int CoatNumber(string id) => CustomCoats.NumberOf(id);

        /// <summary>A made-up coat (any number above 0) as a 512 x 512 texture, to paint a hand-made coat over. Slow: once at most.</summary>
        public static Texture2D CoatTemplate(int number = 1) => CustomCoats.Template(number);

        // ---------------- names ----------------
        /// <summary>Adds names that new pegasi can be given (tame and wild alike).</summary>
        public static void AddNames(params string[] names) => Store.AddNames(names);

        // ---------------- tack ----------------
        /// <summary>
        /// Adds a kind of tack (a saddle, bridle, armour...). <paramref name="make"/> builds what's seen: called once for every
        /// pegasus wearing it, on every game, and again for figurines (at a smaller scale; it's put under a parent that already
        /// has it). It's hung at <paramref name="place"/> and follows that part of the body. <paramref name="speed"/> and
        /// <paramref name="stamina"/> multiply its top speed and how long it can fly (1 = no change). Put tack on with
        /// <see cref="SetTack"/>.
        /// <paramref name="offset"/> moves it from that place, in metres on the full-size pegasus (x right, y up, z forwards).
        /// </summary>
        public static void AddTack(string id, Func<GameObject> make, TackPlace place, float speed = 1f, float stamina = 1f, Vector3 offset = default) =>
            Tack.Add(id, make, place, offset, speed, stamina);

        /// <summary>Host only: puts tack on a pegasus, or takes it off. It's saved, and kept while it's a figurine.</summary>
        public static bool SetTack(PegasusInfo pegasus, string id, bool on) => Tack.Set(pegasus?.P, id, on);

        // ---------------- finding pegasi ----------------
        /// <summary>Every pegasus outdoors on this game, tame and wild.</summary>
        public static IReadOnlyList<PegasusInfo> All => Pegasus.All.Where(p => p != null).Select(PegasusInfo.Of).ToList();

        /// <summary>The pegasus this player is riding, or null.</summary>
        public static PegasusInfo RiddenBy(PlayerControllerB player) => PegasusInfo.Of(Pegasus.RiddenBy(player));

        /// <summary>The pegasus this player is looking at, close enough to get on, or null.</summary>
        public static PegasusInfo LookedAt(PlayerControllerB player) => player == null ? null : PegasusInfo.Of(Riding.LookedAt(player));

        /// <summary>The pegasus on this game object (or its parents), or null.</summary>
        public static PegasusInfo Of(GameObject thing) => thing == null ? null : PegasusInfo.Of(thing.GetComponentInParent<Pegasus>());

        // ---------------- host actions ----------------
        /// <summary>Host only: a new wild pegasus here. coat 0 picks one as usual. Null if not the host or not on a moon.</summary>
        public static PegasusInfo SpawnWild(Vector3 at, int coat = 0)
        {
            if (!Net.IsHost || StartOfRound.Instance == null) return null;
            var data = Store.New(); data.Wild = true;
            data.Coat = coat != 0 ? coat : CustomCoats.PickWild(data.Coat);
            return PegasusInfo.Of(Net.LetOut(data, at, UnityEngine.Random.Range(0f, 360f)));
        }

        /// <summary>Host only: tames a wild pegasus straight away.</summary>
        public static bool Tame(PegasusInfo pegasus)
        {
            var p = pegasus?.P;
            if (!Net.IsHost || p == null || p.Data == null || !p.Data.Wild || p.Dead) return false;
            Wild.Tame(p);
            return true;
        }

        /// <summary>Host only: changes its coat. Saved, and seen by everyone.</summary>
        public static bool SetCoat(PegasusInfo pegasus, int coat)
        {
            var p = pegasus?.P;
            if (!Net.IsHost || p == null || p.Data == null || coat == 0) return false;
            p.Data.Coat = coat; Net.SendInfo(p);
            return true;
        }

        /// <summary>Host only: adds food (0 to 1 is empty to full). Wild ones don't get hungry.</summary>
        public static bool Feed(PegasusInfo pegasus, float amount)
        {
            var p = pegasus?.P;
            if (!Net.IsHost || p == null || p.Data == null || p.Dead) return false;
            p.Data.Food = Mathf.Clamp01(p.Data.Food + amount); Net.SendCare(p);
            return true;
        }

        /// <summary>Host only: changes its health by this much (0 to 1 is dead to healthy). Taking it to 0 kills it as any harm would.</summary>
        public static bool ChangeHealth(PegasusInfo pegasus, float amount)
        {
            var p = pegasus?.P;
            if (!Net.IsHost || p == null || p.Data == null || p.Dead || p.Dying) return false;
            if (amount < 0f) Care.Hurt(p, -amount);
            else { p.Data.Health = Mathf.Clamp01(p.Data.Health + amount); Net.SendCare(p); }
            return true;
        }

        // ---------------- hooks ----------------
        /// <summary>Host: decides how many wild pegasi wait on a moon. Given the moon and the number from the settings; returns
        /// the number to use (0 to 10). Several hooks run in the order they were added.</summary>
        public static event Func<SelectableLevel, int, int> WildCount;

        /// <summary>Everyone: a wild pegasus has been tamed.</summary>
        public static event Action<PegasusInfo> Tamed;

        /// <summary>Everyone: someone got on (the player) or off (null).</summary>
        public static event Action<PegasusInfo, PlayerControllerB> RiderChanged;

        /// <summary>Everyone: a pegasus has died.</summary>
        public static event Action<PegasusInfo> Died;

        /// <summary>Host: a wild pegasus has appeared on the moon.</summary>
        public static event Action<PegasusInfo> WildAppeared;

        internal static int AskWildCount(SelectableLevel level, int n)
        {
            if (WildCount == null) return n;
            foreach (Func<SelectableLevel, int, int> f in WildCount.GetInvocationList())
                try { n = Mathf.Clamp(f(level, n), 0, 10); } catch (Exception e) { Plugin.Log.LogWarning($"A WildCount hook failed: {e.Message}"); }
            return n;
        }

        internal static void Tell<T>(Action<T> what, T arg)
        {
            if (what == null) return;
            foreach (Action<T> f in what.GetInvocationList())
                try { f(arg); } catch (Exception e) { Plugin.Log.LogWarning($"A Pegasus API hook failed: {e.Message}"); }
        }
        internal static void OnTamed(Pegasus p) => Tell(Tamed, PegasusInfo.Of(p));
        internal static void OnDied(Pegasus p) => Tell(Died, PegasusInfo.Of(p));
        internal static void OnWild(Pegasus p) => Tell(WildAppeared, PegasusInfo.Of(p));
        internal static void OnRider(Pegasus p)
        {
            if (RiderChanged == null) return;
            var info = PegasusInfo.Of(p); var who = p.RiderPlayer;
            foreach (Action<PegasusInfo, PlayerControllerB> f in RiderChanged.GetInvocationList())
                try { f(info, who); } catch (Exception e) { Plugin.Log.LogWarning($"A Pegasus API hook failed: {e.Message}"); }
        }
    }

    /// <summary>Where tack hangs. Each place follows that part of the body.</summary>
    public enum TackPlace { Back, Neck, Head, Chest, Rump }

    /// <summary>One pegasus, as the API sees it. Read-only: change things with the Api's host actions.</summary>
    public sealed class PegasusInfo
    {
        internal readonly Pegasus P;
        PegasusInfo(Pegasus p) { P = p; }
        internal static PegasusInfo Of(Pegasus p) => p == null ? null : new PegasusInfo(p);

        /// <summary>False once it's gone (a figurine now, left behind, or the lobby closed).</summary>
        public bool Exists => P != null;
        /// <summary>Its saved number: the same for this pegasus as a figurine and in later days.</summary>
        public int Id => P?.Data?.Id ?? 0;
        public string Name => P?.Data?.Name;
        public int Coat => P?.Data?.Coat ?? 0;
        public bool Wild => P?.Data?.Wild ?? false;
        public bool Dead => P != null && (P.Dead || P.Dying);
        /// <summary>0 (starving) to 1 (full).</summary>
        public float Food => P?.Data?.Food ?? 0f;
        /// <summary>0 to 1.</summary>
        public float Health => P?.Data?.Health ?? 0f;
        /// <summary>0 to 1. Flying uses it up.</summary>
        public float Stamina => P != null ? P.Stamina : 0f;
        public int Saddlebags => P?.Data?.Bags ?? 0;
        public bool Flying => P != null && P.Air;
        public PlayerControllerB Rider => P?.RiderPlayer;
        public IReadOnlyList<string> Tack => P?.Data?.Tack != null ? (IReadOnlyList<string>)P.Data.Tack.ToList() : Array.Empty<string>();
        public GameObject GameObject => P != null ? P.gameObject : null;
        public Vector3 Position => P != null ? P.transform.position : Vector3.zero;

        public override bool Equals(object o) => o is PegasusInfo i && i.P == P;
        public override int GetHashCode() => P != null ? P.GetHashCode() : 0;
    }
}
