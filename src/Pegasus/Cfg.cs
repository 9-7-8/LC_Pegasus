using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PegasusMod
{
    /// <summary>Every setting, in BepInEx's config file (nine78.pegasusinajar.cfg: the file keeps its old name, so settings
    /// carry over from Pegasus in a Jar). LethalConfig shows them too.</summary>
    internal class Cfg
    {
        public readonly ConfigEntry<int> BagPrice, CarrotPrice, HayPrice, WildSafe, WildRisky, WildRiskiest, FlyBackPrice, FlyToDoorPrice, SpeedUpgradePrice, HayUpgradePrice, HealthUpgradePrice;
        public readonly ConfigEntry<FlyAccess> FlyBack, FlyToDoor;
        public readonly ConfigEntry<TamingUnlock> Taming;
        public readonly ConfigEntry<BagSale> BagSale;
        public readonly ConfigEntry<UpgradeSale> UpgradesFrom;
        public readonly ConfigEntry<bool> Figurines, CrewCanHurt, HaynetCallsWild, IdleAnimations;
        public readonly ConfigEntry<Key> BagKey, UnloadKey, WhistleKey, FlyBackKey, FlyToDoorKey;
        public readonly ConfigEntry<string> MoonCounts;
        public readonly ConfigEntry<float> RidingHunger, IdleHunger, Grazing, CarrotFood, Healing, LightningDamage, Volume;
        public readonly ConfigEntry<float> TameChance, TameBonus, ThrowMin, ThrowMax, ThrowDeath;
        public readonly ConfigEntry<float> Speed, WeightEffect, StartTime, GroundStop, AirStop, GroundTurn, AirTurn, Climb, Stamina, Rest, MaxHeight, DiveGain, ClimbLoss, LevelEase;
        public readonly ConfigEntry<float> Wander, ReturnMin, ReturnMax, WhistleRange;
        readonly ConfigFile file;

        public Cfg(ConfigFile c)
        {
            ConfigEntry<float> F(string s, string k, float v, float lo, float hi, string d) => c.Bind(s, k, v, new ConfigDescription(d, new AcceptableValueRange<float>(lo, hi)));

            file = c;
            const string P = "Tame pegasi";
            Figurines = c.Bind(P, "FigurinesWhenLeaving", true, "When the ship takes off, every tame pegasus that isn't on board becomes a little figurine on the ship's floor, and wakes up again once the ship has landed. One inside the ship always does, with this on or off. With it off, any left outdoors are left behind for good. At the Company with Company R&D installed, one left outdoors stays there instead, and is fed while you're away.");
            WhistleKey = c.Bind(P, "WhistleKey", Key.K, "The key that whistles for your tame pegasi: every one that can hear you comes to you, and then stays there. Only outdoors or in the ship, not inside the facility. Each player can choose their own.");
            FlyBackKey = c.Bind(P, "FlyBackKey", Key.H, "While riding outdoors: the pegasus flies you back to the ship on its own, glides in through the door and walks to beside the lever. Press a move, rise or sink key (or this key again) to take the reins back. Each player can choose their own. None: no key.");
            FlyBack = c.Bind(P, "FlyBackToShip", FlyAccess.CompanyRnD, "Whether the fly back key works. CompanyRnD (the default) = with Company R&D installed, only once the crew has researched Pegasus ship homing (one level, paid in scrap at the bench; the store doesn't sell it), and without Company R&D the same as StorePurchase; StorePurchase = only once the crew has bought Ship homing in the terminal store, in the Pegasus section with hay and saddlebags (saved with the ship, lost when the crew is fired); On = always; Off = never. The host's setting applies to everyone.");
            FlyBackPrice = c.Bind(P, "FlyBackToShipPrice", 200, new ConfigDescription("What Ship homing costs in the terminal store, with FlyBackToShip set to StorePurchase (or CompanyRnD without Company R&D). The host's price applies.", new AcceptableValueRange<int>(0, 10000)));
            FlyToDoorKey = c.Bind(P, "FlyToMainEntranceKey", Key.J, "While riding outdoors: the pegasus flies you to the facility's main entrance on its own and lands just in front of it. Press a move, rise or sink key (or this key again) to take the reins back. Not at the Company (it has no entrance). Each player can choose their own. None: no key.");
            FlyToDoor = c.Bind(P, "FlyToMainEntrance", FlyAccess.CompanyRnD, "Whether the fly to the main entrance key works. CompanyRnD (the default) = with Company R&D installed, only once the crew has researched Pegasus main door homing (one level, paid in scrap at the bench; the store doesn't sell it), and without Company R&D the same as StorePurchase; StorePurchase = only once the crew has bought Main door homing in the terminal store, in the Pegasus section with hay and saddlebags (saved with the ship, lost when the crew is fired); On = always; Off = never. The host's setting applies to everyone.");
            FlyToDoorPrice = c.Bind(P, "FlyToMainEntrancePrice", 200, new ConfigDescription("What Main door homing costs in the terminal store, with FlyToMainEntrance set to StorePurchase (or CompanyRnD without Company R&D). The host's price applies.", new AcceptableValueRange<int>(0, 10000)));
            WhistleRange = F(P, "WhistleRange", 150f, 10f, 1000f, "How far away a tame pegasus can hear your whistle (m).");

            const string R = "Riding";
            Speed = F(R, "Speed", 1f, 0.1f, 5f, "How fast it goes, compared with a running player who isn't carrying anything. It's the same on the ground and in the air.");
            WeightEffect = F(R, "WeightEffect", 0.25f, 0f, 2f, "How much weight slows it, compared with how much it slows a player. 0.25 = a quarter as much, so 105 lb leaves it at 80% speed.");
            StartTime = F(R, "SecondsToFullSpeed", 1.5f, 0.1f, 10f, "How long it takes to reach full speed.");
            GroundStop = F(R, "SecondsToStopOnGround", 1.5f, 0.1f, 10f, "How long it takes to stop from full speed on the ground.");
            AirStop = F(R, "SecondsToStopInAir", 3.5f, 0.1f, 20f, "How long it takes to stop from full speed in the air, before it hovers.");
            GroundTurn = F(R, "TurnOnGround", 120f, 10f, 720f, "How fast it turns on the ground, in degrees a second.");
            AirTurn = F(R, "TurnInAir", 75f, 10f, 720f, "How fast it turns in the air, in degrees a second.");
            Climb = F(R, "ClimbSpeed", 0.6f, 0.1f, 2f, "How fast it rises and sinks, compared with how fast it goes forwards.");
            DiveGain = F(R, "DiveAcceleration", 4f, 0f, 30f, "How fast it picks up speed diving (m/s each second), going straight down; less the shallower the dive. There's no top speed going down. Swift wings make it more. 0 = diving doesn't speed it up. Each rider's own setting applies to their ride.");
            ClimbLoss = F(R, "ClimbDeceleration", 4f, 0f, 30f, "How fast it loses speed climbing (m/s each second), going straight up; less the shallower the climb. It never goes slower than the rider's walking speed. 0 = climbing doesn't slow it.");
            LevelEase = F(R, "LevelFlightEase", 2f, 0.1f, 30f, "How fast it goes back to its normal speed in level flight or hovering, after a dive or a climb (m/s each second). The fly-by-itself flights (H, J) always go at the normal speed.");
            Stamina = F(R, "FlyingSeconds", 90f, 1f, 3600f, "How long it can stay in the air, including hovering. When it runs out, it glides down.");
            Rest = F(R, "RestSeconds", 30f, 1f, 3600f, "How long it takes to get all its stamina back on the ground.");
            MaxHeight = F(R, "MaxHeight", 60f, 5f, 300f, "How far above the highest outdoor monster point on the moon it can fly (m).");

            const string S = "Saddlebags";
            BagPrice = c.Bind(S, "SaddlebagPrice", 60, new ConfigDescription("What a saddlebag costs in the store. Restart the game after changing it.", new AcceptableValueRange<int>(0, 10000)));
            BagKey = c.Bind(S, "BagKey", Key.B, "The key that puts what you're holding in a saddlebag. With empty hands, it takes the last item out. Each player can choose their own.");
            UnloadKey = c.Bind(S, "UnloadKey", Key.U, "The key that puts everything in the saddlebags in the ship, when the pegasus is close to it: onto the ship's floor, or with ShipInventoryUpdated (once the ship has its chute) straight into the ship inventory. Each player can choose their own.");

            const string D = "Company R&D";
            Taming = c.Bind(D, "TamingUnlockedBy", TamingUnlock.Free, "With Company R&D installed: CompanyRnD = nobody can tame a wild pegasus (ride it or feed it a carrot) until the crew has researched Pegasus taming; Free = anyone can tame from the start. Without Company R&D it's always free. The host's setting applies to everyone.");
            BagSale = c.Bind(D, "SaddlebagSoldBy", PegasusMod.BagSale.Store, "With Company R&D installed: CompanyRnD = saddlebags are a research project (after Pegasus taming), then each player buys them in CRD STORE and the game's store doesn't sell them; Store = the game's store sells them. Without Company R&D they're always in the store. The host's setting applies to everyone.");
            UpgradesFrom = c.Bind(D, "UpgradesFrom", UpgradeSale.CompanyRnD, "The three pegasus upgrades (Swift wings, Strong back, Hardy heart). CompanyRnD (the default) = with Company R&D installed, each is its own research project, paid in scrap like Company R&D's other projects, and the store doesn't sell them; Store = they're bought in the terminal store for credits. Without Company R&D they're always in the store. The host's setting applies to everyone. Restart the game after changing it.");

            const string U = "Upgrades";
            SpeedUpgradePrice = c.Bind(U, "SwiftWingsPrice", 300, new ConfigDescription("What Swift wings costs in the terminal store (tame pegasi fly 25% faster), when the upgrades are sold in the store. Bought once for the whole crew, saved with the ship, lost when the crew is fired. The host's price applies.", new AcceptableValueRange<int>(0, 10000)));
            HayUpgradePrice = c.Bind(U, "StrongBackPrice", 250, new ConfigDescription("What Strong back costs in the terminal store (tame pegasi eat a third less, and weight slows them half as much). The host's price applies.", new AcceptableValueRange<int>(0, 10000)));
            HealthUpgradePrice = c.Bind(U, "HardyHeartPrice", 350, new ConfigDescription("What Hardy heart costs in the terminal store (tame pegasi have 50% more health: every hit takes a third less). The host's price applies.", new AcceptableValueRange<int>(0, 10000)));

            const string H = "Food and health";
            RidingHunger = F(H, "RidingHunger", 12f, 0f, 100f, "How much of its food it uses each minute while it's being ridden with no weight (%). It's twice as much at 200 lb, and keeps going up after that.");
            IdleHunger = F(H, "IdleHunger", 2f, 0f, 100f, "How much of its food it uses each minute when nobody is riding it and it can't graze: in the air, or at the Company (%).");
            Grazing = F(H, "GrazingPerTrip", 50f, 0f, 1000f, "How much food it would get from grazing for a whole trip, after its normal hunger (%). It grazes when nobody is riding it and it's on the ground, but never at the Company.");
            HayPrice = c.Bind(H, "HayPrice", 50, new ConfigDescription("What it costs to fill the haynet. A full net can feed two empty pegasi completely, or be shared.", new AcceptableValueRange<int>(0, 10000)));
            CarrotPrice = c.Bind(H, "CarrotPrice", 30, new ConfigDescription("What a carrot costs in the store. Restart the game after changing it.", new AcceptableValueRange<int>(0, 10000)));
            CarrotFood = F(H, "CarrotFood", 10f, 0f, 100f, "How much food a carrot gives a tame pegasus (%). It tames a wild one instead.");
            Healing = F(H, "HealingPerMinute", 5f, 0f, 100f, "How much health it gets back each minute when it's more than half full (%).");
            LightningDamage = F(H, "LightningDamage", 80f, 0f, 100f, "How much health lightning takes when it strikes the pegasus (%). Anyone close by is hurt or killed by it as usual.");
            CrewCanHurt = c.Bind(H, "CrewCanHurtIt", false, "Hits from other players on its rider hurt it too.");

            const string T = "Wild pegasi";
            WildSafe = c.Bind(T, "OnSafeMoons", 1, new ConfigDescription("How many wild pegasi wait on a moon with risk level D, C, B or A, every time you land (never at the Company). Moons with a risk level of their own count as these.", new AcceptableValueRange<int>(0, 10)));
            WildRisky = c.Bind(T, "OnRiskyMoons", 2, new ConfigDescription("How many wait on a moon with risk level S or S+.", new AcceptableValueRange<int>(0, 10)));
            WildRiskiest = c.Bind(T, "OnRiskiestMoons", 3, new ConfigDescription("How many wait on a moon with risk level S++ or S+++.", new AcceptableValueRange<int>(0, 10)));
            MoonCounts = c.Bind(T, "MoonCounts", "", "Your own numbers for some moons, which replace the ones above. For example: Experimentation:2, March:0");
            TameChance = F(T, "TameChance", 25f, 0f, 100f, "The chance that jumping on a wild one tames it the first time (%).");
            TameBonus = F(T, "TameChanceAfterEachThrow", 15f, 0f, 100f, "How much that chance goes up each time it throws someone off (%). Jumping off early doesn't change it.");
            ThrowMin = F(T, "ThrowHeightAtLeast", 18f, 0f, 100f, "The lowest it climbs before it throws its rider off (m). The fall always hurts, from any height, but only ThrowDeathChance decides whether it kills.");
            ThrowMax = F(T, "ThrowHeightAtMost", 34f, 0f, 100f, "The highest it climbs before it throws its rider off (m).");
            HaynetCallsWild = c.Bind(T, "HaynetCallsWildOnes", true, "While the ship is landed and the haynet has hay, wild pegasi anywhere outdoors on the moon come to it once for a meal (an eighth of a full net). The meal counts as one more try for taming (TameChanceAfterEachThrow), and afterwards it stays near the ship.");
            ThrowDeath = F(T, "ThrowDeathChance", 10f, 0f, 100f, "The chance that being thrown off kills the rider (%). The host rolls it once for each throw, so it's the same for everyone. Otherwise the landing hurts like a bad fall (30 to 80 health), but always leaves them alive. 0 = a throw never kills, 100 = it always does.");

            const string O = "Sounds";
            Volume = F(O, "Volume", 0.6f, 0f, 1f, "How loud its sounds are. 0 turns them off. Each player can choose their own, and monsters can't hear them.");

            const string L = "Looks";
            IdleAnimations = c.Bind(L, "IdleAnimations", true, "While it stands still with nobody on it, it holds its head up and looks around, flicks its ears and tail, breathes, rests a hind leg, and now and then grazes, shakes its head or settles its wings. Off = it just stands. Each player can choose their own; the occasional moves are timed the same way on every game, so everyone who has it on sees the same ones.");

            const string W = "Wandering";
            Wander = F(W, "Distance", 40f, 2f, 200f, "How far a wild pegasus wanders from where it was found, in any direction (m). Tame ones don't wander: they stay where you got off.");
            ReturnMin = F(W, "ReturnAfterAtLeast", 60f, 5f, 3600f, "The shortest time before a wild pegasus goes back to where it was found (seconds).");
            ReturnMax = F(W, "ReturnAfterAtMost", 180f, 5f, 3600f, "The longest time before a wild pegasus goes back to where it was found (seconds).");
        }

        /// <summary>The jar's old price, for refunds (0.3.0 took the jar out). Read from the old setting if it's still in the file.</summary>
        internal int OldJarPrice
        {
            get
            {
                foreach (var kv in Orphans()) if (kv.Key.Section == "Jar" && kv.Key.Key == "Price" && int.TryParse(kv.Value, out int v)) return Mathf.Clamp(v, 0, 10000);
                return 120;
            }
        }

        static readonly string[][] gone = { new[] { "Jar", "Price" }, new[] { "Jar", "NewJarsHaveAPegasus" }, new[] { "Jar", "PutAwayWhenLeaving" }, new[] { "Wandering", "WaitAtJar" },
            new[] { "Wild pegasi", "ChanceOnSafestMoons" }, new[] { "Wild pegasi", "ChanceOnRiskiestMoons" }, new[] { "Wild pegasi", "MoonChances" } };

        /// <summary>Takes old settings out of the file (the jar's, and the wild pegasi's chances before 0.3.2: they do nothing now). BepInEx keeps settings it doesn't know as
        /// "orphans" and writes them back, so they're removed from that list.</summary>
        internal void ForgetOldSettings()
        {
            var orphans = Orphans();
            int n = 0;
            foreach (var g in gone) if (orphans.Remove(new ConfigDefinition(g[0], g[1]))) n++;
            if (n > 0) { file.Save(); Plugin.Log.LogInfo($"Took {n} old settings out of the settings file"); }
        }

        Dictionary<ConfigDefinition, string> Orphans()
        {
            var prop = typeof(ConfigFile).GetProperty("OrphanedEntries", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return prop?.GetValue(file) as Dictionary<ConfigDefinition, string> ?? new Dictionary<ConfigDefinition, string>();
        }
    }
}
