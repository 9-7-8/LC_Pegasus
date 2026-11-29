using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>A pegasus you keep in a jar and ride outdoors.
    /// The host decides who rides, what's in each jar and what's saved. Whoever is riding moves the pegasus; otherwise the host does.</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("evaisa.lethallib")]
    [BepInDependency("nine78.companyrnd", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.pegasusinajar", Name = "Pegasus in a Jar", Version = "0.0.1";
        internal static ManualLogSource Log;
        internal static Cfg C;

        void Awake()
        {
            Log = Logger;
            C = new Cfg(Config);
            Model.Load();
            Pegasus.Register();
            Jar.Register();
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            var runner = new GameObject("Pegasus.Runner");
            DontDestroyOnLoad(runner);
            runner.hideFlags = HideFlags.HideAndDontSave;
            var hud = runner.AddComponent<Hud>();
            SelfTest.Start(hud); // only with --pegasus-selftest
            Log.LogInfo($"{Name} {Version} loaded");
        }
    }

    internal class Cfg
    {
        public readonly ConfigEntry<int> JarPrice;
        public readonly ConfigEntry<bool> FullJars, PutAway;
        public readonly ConfigEntry<float> Speed, WeightEffect, StartTime, GroundStop, AirStop, GroundTurn, AirTurn, Climb, Stamina, Rest, MaxHeight;
        public readonly ConfigEntry<float> Wander, ReturnMin, ReturnMax, WaitAtJar;

        public Cfg(ConfigFile c)
        {
            ConfigEntry<float> F(string s, string k, float v, float lo, float hi, string d) => c.Bind(s, k, v, new ConfigDescription(d, new AcceptableValueRange<float>(lo, hi)));

            const string J = "Jar";
            JarPrice = c.Bind(J, "Price", 120, new ConfigDescription("What a jar costs in the store. Restart the game after changing it.", new AcceptableValueRange<int>(0, 10000)));
            FullJars = c.Bind(J, "NewJarsHaveAPegasus", true, "New jars come with a tame pegasus inside. This is for testing, until there are wild ones to find.");
            PutAway = c.Bind(J, "PutAwayWhenLeaving", false, "When the ship leaves, pegasi that are still outdoors go into empty jars in the ship, one in each. Any without a jar are left behind. It doesn't do anything at the Company if Company R&D is installed, because they stay there.");

            const string R = "Riding";
            Speed = F(R, "Speed", 1f, 0.1f, 5f, "How fast it goes, compared with a running player who isn't carrying anything. It's the same on the ground and in the air.");
            WeightEffect = F(R, "WeightEffect", 0.25f, 0f, 2f, "How much weight slows it, compared with how much it slows a player. 0.25 = a quarter as much, so 105 lb leaves it at 80% speed.");
            StartTime = F(R, "SecondsToFullSpeed", 1.5f, 0.1f, 10f, "How long it takes to reach full speed.");
            GroundStop = F(R, "SecondsToStopOnGround", 1.5f, 0.1f, 10f, "How long it takes to stop from full speed on the ground.");
            AirStop = F(R, "SecondsToStopInAir", 3.5f, 0.1f, 20f, "How long it takes to stop from full speed in the air, before it hovers.");
            GroundTurn = F(R, "TurnOnGround", 120f, 10f, 720f, "How fast it turns on the ground, in degrees a second.");
            AirTurn = F(R, "TurnInAir", 75f, 10f, 720f, "How fast it turns in the air, in degrees a second.");
            Climb = F(R, "ClimbSpeed", 0.6f, 0.1f, 2f, "How fast it rises and sinks, compared with how fast it goes forwards.");
            Stamina = F(R, "FlyingSeconds", 90f, 1f, 3600f, "How long it can stay in the air, including hovering. When it runs out, it glides down.");
            Rest = F(R, "RestSeconds", 30f, 1f, 3600f, "How long it takes to get all its stamina back on the ground.");
            MaxHeight = F(R, "MaxHeight", 60f, 5f, 300f, "How far above the highest outdoor monster point on the moon it can fly (m).");

            const string W = "Wandering";
            Wander = F(W, "Distance", 40f, 2f, 200f, "How far it goes from its jar when nobody is riding it, in any direction (m).");
            ReturnMin = F(W, "ReturnAfterAtLeast", 60f, 5f, 3600f, "The shortest time before it goes back to its jar (seconds).");
            ReturnMax = F(W, "ReturnAfterAtMost", 180f, 5f, 3600f, "The longest time before it goes back to its jar (seconds).");
            WaitAtJar = F(W, "WaitAtJar", 10f, 0f, 600f, "How long it stays by its jar each time it's back (seconds).");
        }
    }
}
