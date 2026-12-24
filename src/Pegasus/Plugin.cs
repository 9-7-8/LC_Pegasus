using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PegasusMod
{
    /// <summary>A pegasus you tame and ride outdoors (called Pegasus in a Jar before 0.3.0, when the jar was taken out). The GUID
    /// and the settings file keep their old names, so saves and settings carry over.
    /// The host decides who rides, where each one stays and what's saved. Whoever is riding moves the pegasus; otherwise the host does.</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency("ainavt.lc.lethalconfig", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.elitemastereric.coroner", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("evaisa.lethallib")]
    [BepInDependency("nine78.companyrnd", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(StoreSectionsSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency(ShipInventorySupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.pegasusinajar", Name = "Pegasus", Version = "0.6.22";
        internal static ManualLogSource Log;
        internal static Cfg C;
        /// <summary>Runs coroutines that must outlive a pegasus (the ship inventory hand-over).</summary>
        internal static MonoBehaviour Runner;

        void Awake()
        {
            Log = Logger;
            C = new Cfg(Config);
            Jar.Refund = C.OldJarPrice; // what an old jar is paid back with, before its setting is cleared out
            C.ForgetOldSettings();
            LethalConfigSupport.TryRegister(Config, "Tame a wild pegasus and ride it. It stays where you get off. Prices need a restart.", Logger, "Looks/IdleAnimations",
                "Tame pegasi/FlyBackToShip", "Tame pegasi/FlyBackToShipPrice", "Tame pegasi/FlyToMainEntrance", "Tame pegasi/FlyToMainEntrancePrice",
                "Upgrades/SwiftWingsPrice", "Upgrades/StrongBackPrice", "Upgrades/HardyHeartPrice");
            FlyUnlocks.Watch(); // the host tells everyone at once when it changes them
            Upgrades.Watch();
            CoronerSupport.Setup();
            Model.Load();
            Pegasus.Register();
            Jar.Register();
            Figurine.Register();
            Saddlebag.Register();
            Carrot.Register();
            CrdResearch.Register(); // after the saddlebag exists: CRD STORE sells it by name
            StoreSectionsSupport.Register(); // its own PEGASUS store section, with Store Sections installed
            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
            var runner = new GameObject("Pegasus.Runner");
            DontDestroyOnLoad(runner);
            runner.hideFlags = HideFlags.HideAndDontSave;
            var hud = runner.AddComponent<Hud>();
            Runner = hud;
            runner.AddComponent<CrdWatch>();
#if DEBUG // the self-test is only in Debug builds (tools/selftest.sh); release builds have no test code
            SelfTest.Start(hud); // only with --pegasus-selftest
            MpItemsTest.Start(hud); // only with --pegasus-mp-items (a client carries our items into the ship, 5gj)
            PegIdleTest.Start(hud); // only with --peg-idle-test (the idle moves on a moon the harness landed on)
#endif
            Log.LogInfo($"{Name} {Version} loaded");
        }
    }
}
