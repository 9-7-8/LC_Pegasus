using System;
using System.Linq;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>With Company R&D, things left at the Company stay there, and so do pegasi. One left outdoors is there, where
    /// it was left, the next time you land, and it has been fed. Without Company R&D it becomes a figurine in the ship like anywhere else
    /// (FigurinesWhenLeaving), or is left behind for good if that's off.
    /// Company R&D 0.18.0 and newer tell us through their Api (api review A2): whether it's the Company and things are
    /// kept (AtCompany, KeepsItemsAtCompany), the fired setting (KeepsStorageWhenFired), when its own items are back
    /// (StorageRestored) and when the crew is fired (StorageFired). Older versions: the old copy of its rules (the scene
    /// name, its config entry by name, a 3.5 s wait, our own fired patch).</summary>
    internal static class CompanyStay
    {
        const string Guid = "nine78.companyrnd", Scene = "CompanyBuilding";
        static bool back;            // they've been put back this visit
        static float since = -1f;
        static bool crdBack;         // Company R&D said its items are back (this visit)

        static bool Installed => Chainloader.PluginInfos.ContainsKey(Guid);

        // ---------------- Company R&D's Api (0.18.0+) ----------------
        static bool looked;
        static Func<bool> atCompany, keepsItems, keepsWhenFired;
        /// <summary>Company R&D has the storage API (0.18.0+), and we're hooked to its events.</summary>
        internal static bool UsesApi { get { Hook(); return atCompany != null; } }

        static void Hook()
        {
            if (looked) return;
            looked = true;
            if (!Installed) return;
            try
            {
                // the type from Company R&D's own assembly, not any type of that name
                var api = Chainloader.PluginInfos[Guid].Instance?.GetType().Assembly.GetType("CompanyRnD.Api");
                var restored = api?.GetEvent("StorageRestored");
                var fired = api?.GetEvent("StorageFired");
                if (restored == null || fired == null) { Plugin.Log.LogInfo("Company R&D is older than 0.18.0: pegasi left at the Company follow a copy of its rules"); return; }
                Func<bool> Prop(string name) => AccessTools.MethodDelegate<Func<bool>>(AccessTools.PropertyGetter(api, name));
                var a = Prop("AtCompany"); var k = Prop("KeepsItemsAtCompany"); var f = Prop("KeepsStorageWhenFired");
                restored.AddEventHandler(null, new Action(() => crdBack = true));
                fired.AddEventHandler(null, new Action<bool>(OnFired));
                atCompany = a; keepsItems = k; keepsWhenFired = f;
                Plugin.Log.LogInfo("Pegasi left at the Company: using Company R&D's storage API");
            }
            catch (Exception e) { atCompany = null; Plugin.Log.LogWarning("Couldn't use Company R&D's storage API, so pegasi left at the Company follow a copy of its rules: " + e.GetBaseException().Message); }
        }

        /// <summary>Things left here will be kept (Company R&amp;D's own rule).</summary>
        internal static bool Here
        {
            get
            {
                // asked often, so a failing Company R&D isn't logged each time: then it isn't the Company
                if (UsesApi) { try { return atCompany() && keepsItems(); } catch { return false; } }
                return Installed && StartOfRound.Instance?.currentLevel != null && StartOfRound.Instance.currentLevel.sceneName == Scene;
            }
        }

        /// <summary>Company R&D's own setting for what's stored there when you're fired.</summary>
        internal static bool KeptWhenFired
        {
            get
            {
                if (!Installed) return false;
                // Company R&D's own default is to keep what's stored, so that is the answer when it can't be asked
                if (UsesApi) { try { return keepsWhenFired(); } catch { return true; } }
                var c = Chainloader.PluginInfos[Guid].Instance?.Config;
                return c == null || !c.TryGetEntry<bool>("Getting fired", "KeepScrap", out var e) || e.Value;
            }
        }

        /// <summary>Host: remember these. Pegasi outdoors will be put back.</summary>
        internal static void Remember()
        {
            foreach (var p in Pegasus.All.Where(p => p != null && p.Data != null && !p.Dead && !p.Dying && p.Net_ != null && p.Net_.IsSpawned))
            {
                var at = p.Home != Vector3.zero ? p.Home : p.transform.position;
                p.Data.Stays = true; p.Data.X = at.x; p.Data.Y = at.y; p.Data.Z = at.z; p.Data.Yaw = p.Yaw; p.Data.Stamina = p.Stamina;
            }
        }

        /// <summary>Host, every frame: puts them back once Company R&D has put its own items back (its StorageRestored event;
        /// with an older Company R&D, 3.5 s after the Company has loaded).</summary>
        internal static void Tick()
        {
            var sor = StartOfRound.Instance;
            if (sor == null || sor.inShipPhase) crdBack = false; // a new visit starts in orbit
            if (!Net.IsHost || sor == null || sor.inShipPhase || !Here || !SceneManager.GetSceneByName(Scene).isLoaded) { back = false; since = -1f; return; }
            if (back) return;
            if (since < 0f) since = Time.time;
            // the event comes about 1.5 s after the Company loads; if it never comes (an error there), go ahead after 10 s
            if (UsesApi ? !crdBack && Time.time - since < 10f : Time.time - since < 3.5f) return;
            back = true;
            foreach (var d in Store.All.Values.Where(d => d.Stays).ToList())
            {
                d.Stays = false;
                // There's only ever one of each. If it's somehow outdoors or a figurine already, that's the one.
                if (Pegasus.All.Any(p => p.Data?.Id == d.Id) || Object.FindObjectsOfType<Figurine>().Any(f => f.Peg == d.Id)) continue;
                var at = new Vector3(d.X, d.Y, d.Z);
                if (Pegasus.Ground(at, 2f, 4f, out var hit)) at.y = hit.point.y;
                d.Food = 1f; // the Company fed it while you were away
                Net.LetOut(d, at, d.Yaw);
                Plugin.Log.LogInfo($"{d.Name} is still at the Company, and has been fed");
            }
        }

        /// <summary>Host, the crew was fired: pegasi kept at the Company go too, unless Company R&amp;D keeps its storage.</summary>
        static void OnFired(bool kept)
        {
            if (!Net.IsHost || kept) return;
            foreach (var id in Store.All.Values.Where(d => d.Stays || d.Kept).Select(d => d.Id).ToList()) Store.All.Remove(id);
            Store.Save();
        }

        /// <summary>Older Company R&amp;D (no StorageFired event): the same, from our own patch.</summary>
        [HarmonyPatch(typeof(StartOfRound), "playersFiredGameOver")]
        internal static class FiredPatch
        {
            static void Prefix()
            {
                if (!Installed || UsesApi) return;
                OnFired(KeptWhenFired);
            }
        }
    }
}
