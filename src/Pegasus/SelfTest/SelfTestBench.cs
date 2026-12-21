using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PegasusMod
{
    /// <summary>The last part of the self-test, only with --pegasus-rnd: with Company R&D installed too, it lands at the
    /// Company, checks and photographs its research bench, and lets a pegasus out there. Company R&D is only used
    /// through reflection, so the pegasus mod doesn't need it.</summary>
    internal static partial class SelfTest
    {
        static bool WithRnd => Environment.GetCommandLineArgs().Contains("--pegasus-rnd");

        static Type Rnd(string name) => AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "CompanyRnD")?.GetType("CompanyRnD." + name);

        /// <summary>Asks Company R&D to do something, the way its own menus do.</summary>
        static void Ask(params (string name, object value)[] values)
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var type = Rnd("Request") ?? throw new Exception("no Request type");
            var r = Activator.CreateInstance(type, true);
            foreach (var (name, value) in values)
            {
                var f = type.GetField(name, any);
                if (f != null) { f.SetValue(r, value); continue; }
                (type.GetProperty(name, any) ?? throw new Exception("Request has no " + name)).SetValue(r, value);
            }
            var send = Rnd("Net").GetMethods(any).First(m => m.Name == "Send" && m.GetParameters().Length >= 1 && m.GetParameters()[0].ParameterType == type && m.GetParameters().Skip(1).All(p => p.IsOptional));
            send.Invoke(null, new[] { r }.Concat(send.GetParameters().Skip(1).Select(p => p.DefaultValue)).ToArray());
        }

        static IEnumerator BenchPart()
        {
            var sor = StartOfRound.Instance;
            var me = sor.localPlayerController;
            Check("Company R&D is installed too", () => Rnd("Plugin") != null ? null : "it isn't");
            if (Rnd("Plugin") == null) yield break;
            int company = Array.FindIndex(sor.levels, l => l.sceneName == "CompanyBuilding");
            Check("find the Company", () => company >= 0 ? null : "no CompanyBuilding");
            if (company < 0) yield break;
            yield return new WaitForSecondsRealtime(5f);
            sor.ChangeLevelServerRpc(company, Object.FindObjectOfType<Terminal>().groupCredits);
            yield return new WaitForSecondsRealtime(12f);
            sor.StartGameServerRpc();
            yield return Until(() => sor.shipHasLanded && sor.currentLevelID == company, 150f);
            Check("land at the Company", () => sor.shipHasLanded && sor.currentLevelID == company ? null : "didn't land");
            if (!sor.shipHasLanded) yield break;
            GameObject station = null;
            yield return Until(() => (station = GameObject.Find("CompanyRnD.Station0")) != null, 40f); // only finds it once it's been placed
            Check("the first research station is there", () => station != null ? null : "it never appeared");
            if (station == null) yield break;
            yield return Wait(3f);

            var bench = station.transform.Find("Bench");
            var spot = station.transform.Find("Bench/ScrapSpot");
            Check("bench: it's the new table, with both its materials", () =>
            {
                var mats = bench.GetComponentsInChildren<MeshRenderer>().Where(r => !r.transform.IsChildOf(spot)).SelectMany(r => r.sharedMaterials).Where(m => m != null).Select(m => m.name).ToList();
                return mats.Contains("Bench0") && mats.Contains("Bench1") ? null : "its materials are " + string.Join(", ", mats);
            });
            Check("bench: its materials use the game's shader, and have textures", () =>
                bench.GetComponentsInChildren<MeshRenderer>().Where(r => !r.transform.IsChildOf(spot)).SelectMany(r => r.sharedMaterials)
                    .Select(m => m == null ? "one is missing" : !m.shader.isSupported ? $"{m.name}'s shader doesn't work" : m.GetTexture("_BaseColorMap") == null ? $"{m.name} has no picture" : null).FirstOrDefault(x => x != null));
            var up = bench.up;
            float floor = bench.position.y;
            Check("bench: scrap goes exactly on top, 1 m up", () => Near(spot.position.y - floor, 1f, 0.02f, "height"));
            int solid = sor.collidersAndRoomMaskAndDefault;
            Check("bench: its top is solid, from above", () =>
            {
                foreach (var at in new[] { Vector3.zero, bench.forward * 0.35f, -bench.forward * 0.35f, bench.right * 0.2f })
                {
                    if (!Physics.Raycast(spot.position + at + up * 0.6f, -up, out var h, 2f, solid, QueryTriggerInteraction.Ignore)) return $"nothing at {at}";
                    if (!h.collider.transform.IsChildOf(bench)) return $"at {at} it's {h.collider.name}";
                    if (Mathf.Abs(h.point.y - floor - 1f) > 0.03f) return $"at {at} it's {h.point.y - floor:0.000} m up";
                }
                return null;
            });

            me.isInElevator = false; me.isInHangarShipRoom = false; me.isInsideFactory = false;
            // Stand out of the way, a few metres from the station
            var stand = station.transform.position + station.transform.forward * 5f + station.transform.right * 3f;
            if (Pegasus.Ground(stand, 2f, 6f, out var gh)) me.TeleportPlayer(gh.point);
            yield return Wait(1f);
            Vector3 Middle() => bench.position + Vector3.up * 0.75f;
            float face = station.transform.eulerAngles.y;
            // Through the robot's own front, so nothing is behind the camera but open ground
            // From six sides, because the sun could be behind any of them
            Vector3 Station() => station.transform.position + station.transform.forward * 0.4f + Vector3.up * 1.1f;
            foreach (var turn in new[] { 25f, -25f, 85f, -85f, 140f, -140f })
                yield return Picture($"20-bench-{turn:+0;-0}", Middle, face + turn, 2.4f, 0.8f);
            yield return Picture("21-bench-lit", Middle, face + 35f, 2.2f, 0.8f, true);
            yield return Picture("22-bench-above", Middle, face + 50f, 1.4f, 1.5f);
            yield return Picture("22-bench-above-lit", Middle, face + 50f, 1.4f, 1.5f, true);
            foreach (var turn in new[] { 40f, -40f })
                yield return Picture($"23-station-{turn:+0;-0}", Station, face + turn, 3.8f, 0.7f);
            yield return Picture("23-station-lit", Station, face + 40f, 3.4f, 0.7f, true);

            // A real piece of scrap, let go just above the bench
            var item = sor.allItemsList.itemsList.FirstOrDefault(i => i != null && i.itemName == "Dust pan" && i.spawnPrefab != null);
            Check("find a Dust pan", () => item != null ? null : "there isn't one");
            if (item != null)
            {
                var go = Object.Instantiate(item.spawnPrefab, spot.position + Vector3.up * 0.5f, Quaternion.identity, sor.propsContainer);
                var g = go.GetComponent<GrabbableObject>();
                g.fallTime = 0f;
                go.GetComponent<NetworkObject>().Spawn();
                yield return Wait(3f);
                float rests = g.transform.position.y - floor - g.itemProperties.verticalOffset;
                Note($"the Dust pan rests {rests:0.000} m up");
                Check("bench: dropped scrap lands on top, and doesn't sink in", () => Near(rests, 1f, 0.08f, "height"));
                yield return Picture("24-scrap-on-bench", Middle, face + 50f, 1.6f, 1.1f);
                yield return Picture("24-scrap-on-bench-lit", Middle, face - 50f, 1.6f, 1.1f, true);
                g.NetworkObject.Despawn(true);
                yield return Wait(1f);
            }

            // Then the robot's own work, with the scrap it's researching shown on the bench
            Check("the robot can start research", () => { Ask(("Type", "start"), ("Robot", 0), ("GearId", "v_shovel"), ("Track", "effect"), ("Item", "Dust pan"), ("Value", 10), ("Slot", -1)); return null; });
            yield return Until(() => spot.Find("ScrapVisual") != null, 8f);
            yield return Wait(3f);
            Check("bench: the scrap being researched sits on top", () =>
            {
                var v = spot.Find("ScrapVisual");
                if (v == null) return "nothing is shown";
                var rs = v.GetComponentsInChildren<Renderer>();
                return rs.Length == 0 ? "it's invisible" : Near(rs.Min(r => r.bounds.min.y) - floor, 1f, 0.04f, "its lowest point");
            });
            foreach (var turn in new[] { 55f, -55f, 95f, -95f })
                yield return Picture($"25-robot-working-{turn:+0;-0}", Station, face + turn, 3.1f, 0.6f);
            yield return Picture("26-robot-working-lit", Station, face + 60f, 3f, 0.6f, true);

            // Both mods together: a pegasus at the Company
            Net.LetOut(Store.New(), me.transform.position + me.transform.forward * 3f, 0f);
            yield return Wait(2f);
            var p = Pegasus.All.FirstOrDefault();
            if (p != null) yield return ResearchPart(p);
            Check("with both mods, a pegasus at the Company can be ridden", () =>
            {
                if (p == null) return "no pegasus";
                Net.Act("ride", p.Id);
                return p.RiderPlayer == me ? null : "couldn't get on";
            });
            if (p != null)
            {
                yield return Wait(1f);
                Net.Act("off", p.Id);
                var offAt = p.transform.position;
                yield return Wait(1f);
                var b = Mind.Below(offAt);
                bool bad = Area.Lost(b) || Hazard.Body(b, 0f) || !Hazard.GroundBelow(b + Vector3.up * 0.5f, out _);
                Note($"at the Company: got off at {offAt:F1}, ground below {b:F1} (lost {Area.Lost(b)} ({Area.Why(b)}), hazard {Hazard.Body(b, 0f)}, ground {Hazard.GroundBelow(b + Vector3.up * 0.5f, out _)}), home {p.Home:F1}, now {p.transform.position:F1}, {p.Mind.Now}");
                Check("at the Company: its home is where it was got off (or the nearest fine place if that was somewhere bad)", () =>
                    bad ? (Area.Lost(p.Home) || Hazard.Body(p.Home, 0f) ? "its home is somewhere bad too" : Flat(p.Home - offAt) > Plugin.C.Wander.Value + 1f ? $"{Flat(p.Home - offAt):0.0} m away" : null)
                        : Flat(p.Home - offAt) < 1f ? null : $"{Flat(p.Home - offAt):0.0} m away");
                yield return Until(() => p.Mind.AtHome, 30f);
                yield return Picture("27-pegasus-at-the-company", () => p.transform.position + Vector3.up * 1.3f, p.Yaw + 60f, 5.5f, 0.8f);
                var saved = Store.OnDisk();
                GameNetworkManager.Instance.SaveGame(); // what quitting does
                Check("saving during a visit doesn't change the saved pegasi", () => Store.OnDisk() == saved ? null : "it changed");
                yield return StayPart(p, company);
            }
        }

        /// <summary>5hs: with Company R&amp;D, taming and saddlebags are research (0.6.1: off by default; then both switched on as the CompanyRnD settings would).</summary>
        static IEnumerator ResearchPart(Pegasus p)
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var api = Rnd("Api");
            bool IsOn(string id) => (bool)api.GetMethod("IsOn", any).Invoke(null, new object[] { id });
            object Progress(string id)
            {
                var store = Rnd("Store");
                var s = store.GetField("S", any)?.GetValue(null) ?? store.GetProperty("S", any)?.GetValue(null);
                return s.GetType().GetMethod("Progress", any).Invoke(s, new object[] { id });
            }
            void SetResearched(string id, bool v) { var pr = Progress(id); pr.GetType().GetField("Unlocked", any).SetValue(pr, v); }
            void TurnOff(string id, bool off) => api.GetMethod("TurnOff", any).Invoke(null, new object[] { id, off });
            var startAt = p.transform.position;
            // 5ia (0.6.1): by default taming is free and saddlebags are in the game's store; both projects exist but are off
            Check("research: by default Pegasus taming and Saddlebag are off (free, in the store)", () =>
                !IsOn(CrdResearch.TamingId) && !IsOn(CrdResearch.BagId) ? null : $"taming {IsOn(CrdResearch.TamingId)}, saddlebag {IsOn(CrdResearch.BagId)}");
            SetResearched(CrdResearch.TamingId, false);
            Check("research: by default taming isn't locked, even unresearched", () => CrdResearch.TamingLocked ? "it is" : null);
            Check("research: by default saddlebags don't come from Company R&D", () => CrdResearch.BagFromCrd ? "they do" : null);
            yield return Wait(2.5f);
            var term0 = UnityEngine.Object.FindObjectOfType<Terminal>();
            var node0 = term0.terminalNodes.allKeywords.FirstOrDefault(k => k.word == "store")?.specialKeywordResult;
            string page0 = node0 == null ? null : term0.TextPostProcess(node0.displayText, node0);
            Check("research: by default the game's store page lists saddlebags", () => page0 == null ? "no store page" : page0.Contains("Saddlebag") ? null : "not listed");
            // the opt-in settings (CompanyRnD) do what the host's settings would do: switch both projects on
            TurnOff(CrdResearch.TamingId, false); TurnOff(CrdResearch.BagId, false);
            Check("research: Pegasus taming and Saddlebag are Company R&D projects, both on", () =>
                IsOn(CrdResearch.TamingId) && IsOn(CrdResearch.BagId) ? null : $"taming {IsOn(CrdResearch.TamingId)}, saddlebag {IsOn(CrdResearch.BagId)}");
            var me = StartOfRound.Instance.localPlayerController;
            SetResearched(CrdResearch.TamingId, false);
            Check("research: before it's researched, taming is locked", () => CrdResearch.TamingLocked ? null : "it isn't");
            bool wasWild = p.Data.Wild;
            p.Data.Wild = true;
            Net.Act("ride", p.Id);
            yield return Wait(1f);
            Check("research: a wild pegasus can't be ridden before taming is researched", () => p.Rider < 0 ? null : "someone got on");
            SetResearched(CrdResearch.TamingId, true);
            Check("research: once researched, taming isn't locked", () => CrdResearch.TamingLocked ? "still locked" : null);
            p.Data.Wild = wasWild;
            SetResearched(CrdResearch.TamingId, false);
            Check("research: saddlebags come from Company R&D", () => CrdResearch.BagFromCrd ? null : "they don't");
            yield return Wait(2.5f); // the watcher takes them off the store within 2 s
            var term = UnityEngine.Object.FindObjectOfType<Terminal>();
            Check("research: the game's BUY no longer orders a saddlebag", () =>
            {
                var buy = term.terminalNodes.allKeywords.First(k => k.word == "buy");
                var hit = buy.compatibleNouns.FirstOrDefault(n => n.noun != null && n.result != null && n.result.buyItemIndex >= 0 && term.buyableItemsList[n.result.buyItemIndex]?.itemName == "Saddlebag");
                return hit == null ? null : $"BUY {hit.noun.word} still orders it";
            });
            var storeNode = term.terminalNodes.allKeywords.FirstOrDefault(k => k.word == "store")?.specialKeywordResult;
            string page = storeNode == null ? null : term.TextPostProcess(storeNode.displayText, storeNode);
            Check("research: the game's store page doesn't list saddlebags", () => page == null ? "no store page" : page.Contains("* Saddlebag  //") ? "still listed" : null);
            Check("research: the carrot is still in the game's store", () => page != null && page.Contains("Carrot") ? null : "it's gone");
            TurnOff(CrdResearch.TamingId, true); TurnOff(CrdResearch.BagId, true); // back to the defaults
            Stand(p, startAt); // the waits above let it wander off, and the next check rides it
            yield return Wait(0.5f);
        }

        static IEnumerator Leave()
        {
            var sor = StartOfRound.Instance; var me = sor.localPlayerController;
            me.TeleportPlayer(sor.playerSpawnPositions[0].position);
            me.isInElevator = true; me.isInHangarShipRoom = true;
            yield return Wait(1f);
            sor.EndGameServerRpc((int)me.playerClientId);
            yield return Until(() => sor.inShipPhase, 90f);
            yield return new WaitForSecondsRealtime(6f);
        }

        static IEnumerator Land(int level)
        {
            var sor = StartOfRound.Instance;
            sor.ChangeLevelServerRpc(level, Object.FindObjectOfType<Terminal>().groupCredits);
            yield return new WaitForSecondsRealtime(12f);
            sor.currentLevel.currentWeather = LevelWeatherType.None;
            sor.StartGameServerRpc();
            yield return Until(() => sor.shipHasLanded && sor.currentLevelID == level, 150f);
            yield return Wait(6f);
        }

        /// <summary>Leaves one pegasus outdoors at the Company and another as a figurine in the ship, goes to another moon, then
        /// comes back. The one at the Company has been fed (her ask, 2026-12-06).</summary>
        static IEnumerator StayPart(Pegasus p, int company)
        {
            var sor = StartOfRound.Instance; var me = sor.localPlayerController;
            int id = p.Data.Id, coat = p.Data.Coat; string name = p.Data.Name;
            yield return Wait(1f);
            var home = p.Home;
            Check("at the Company: it's at its home, staying put", () => Flat(p.Home - p.transform.position) < 1f ? null : $"{Flat(p.Home - p.transform.position):0.0} m away, {p.Mind.Now}");

            var d2 = Store.New(); int id2 = d2.Id, coat2 = d2.Coat; string name2 = d2.Name;
            var shipSpot = sor.elevatorTransform.position + sor.elevatorTransform.rotation * new Vector3(-1f, 0.5f, -5f);
            var inShip = Net.LetOut(d2, shipSpot, 0f);
            yield return Wait(1f);
            Check("a second one, in the ship, is a different pegasus", () => id2 > 0 && id2 != id && inShip != null && inShip.InShipNow ? null : $"{id2} and {id}");

            // saddlebags with something in one, some hunger, and hay left over
            p.Data.Bags = 3; p.Data.Food = 0.6f; p.Data.Health = 0.8f;
            Check("at the Company, it can't graze, so it gets hungry", () => Near(Care.FoodRate(p) * 60f, -0.02f, 0.0001f, "each minute"));
            Haynet.Set(1.7f); // above the old full net (1), so a save that cut it to 1 would show
            Stand(p, home);
            GoOutdoors(me, Beside(p, 2f));
            var packed = Spawn<GrabbableObject>(Any(i => i.isScrap && !i.twoHanded), Beside(p, 2f), 47);
            string packedName = packed.itemProperties.itemName;
            yield return Wait(0.7f);
            Net.Act("load", p.Id, packed.NetworkObjectId);
            yield return Wait(0.8f);
            Check("at the Company: an item goes in its bags", () => p.Packed.Contains(packed) ? null : Bags(p));

            yield return Leave();
            float healthLeft = Store.Get(id).Health;
            Check("hay left in the haynet stays when the ship leaves (0.6.10)", () => Near(Haynet.Hay, 1.7f, 0.0001f, "hay"));
            Check("after leaving the Company, the one outdoors isn't a figurine but stays there, remembered", () =>
                !sor.inShipPhase ? "the ship didn't leave" : Pegasus.All.Count > 0 ? "one is still outdoors" : Object.FindObjectsOfType<Figurine>().Any(f => f.Peg == id) ? "it's a figurine"
                : !Store.All.TryGetValue(id, out var d) ? "it's been forgotten" : !d.Stays ? "it isn't marked as staying" : null);
            Check("the one in the ship is a figurine", () => Object.FindObjectsOfType<Figurine>().Count(f => f.Peg == id2 && f.isInShipRoom) == 1 ? null : "it isn't");
            GameNetworkManager.Instance.SaveGame();
            Check("saving in orbit keeps both of them", () => !Store.All.ContainsKey(id) ? "lost the one outdoors" : !Store.All.ContainsKey(id2) ? "lost the figurine" : null);
            Check("saving in orbit keeps the haynet's hay (0.6.10)", () => Near(ES3.Load(Haynet.HaySaveKey, GameNetworkManager.Instance.currentSaveFileName, -1f), 0.7f, 0.0001f, "saved hay"));
            Store.Load();
            Check("both are still there, unchanged, after loading the save again", () =>
                Store.All.TryGetValue(id, out var a) && a.Stays && a.Coat == coat && a.Name == name && Store.All.TryGetValue(id2, out var b) && b.Coat == coat2 && b.Name == name2 ? null : "something changed");

            yield return Land(Array.FindIndex(sor.levels, l => l.sceneName == "Level1Experimentation"));
            Check("it doesn't follow you to another moon", () => !sor.shipHasLanded ? "didn't land" : Pegasus.All.Any(x => x.Data?.Id == id) ? "it's here" : Store.All.ContainsKey(id) ? null : "it's been forgotten");
            yield return Leave();

            yield return Land(company);
            Note("Company storage: " + (CompanyStay.UsesApi ? "Company R&D's API (StorageRestored)" : "the copied rules (Company R&D before 0.18.0)"));
            yield return Until(() => Pegasus.All.Any(x => x.Data?.Id == id), 12f);
            var again = Pegasus.All.FirstOrDefault(x => x.Data?.Id == id);
            Check("back at the Company: it's still there, where it was left, and it's the same one", () =>
                !sor.shipHasLanded || sor.currentLevelID != company ? "didn't land" : again == null ? "it isn't" : again.Data.Coat != coat || again.Data.Name != name ? $"it's {again.Data.Name}" : Flat(again.transform.position - home) > 1f ? $"{Flat(again.transform.position - home):0.0} m away" : null);
            Note($"stay: health {healthLeft:0.000} when the ship left; food {again?.Data.Food:0.000} and health {again?.Data.Health:0.000} soon after landing again");
            Check("its saddlebags are still on, and it has been fed while you were away", () => again == null ? "no pegasus" : again.Data.Bags != 3 || again.Anim.Bags.Count != 3 ? Bags(again)
                : Near(again.Data.Food, 1f, 0.01f, "food")
                // fed, it heals (HealingPerMinute, 5 % a minute by default) from landing until this check, a second or two more
                // when the put-back waits for Company R&D's StorageRestored: so health may be a little above what it left with
                ?? (again.Data.Health < healthLeft - 0.02f || again.Data.Health > healthLeft + 0.04f ? $"health {again.Data.Health:0.00}, left with {healthLeft:0.00} (-0.02 to +0.04)" : null));
            var kept = Object.FindObjectsOfType<GrabbableObject>().Where(g => g.itemProperties.itemName == packedName && g.scrapValue == 47).ToList();
            Check("Company R&D kept what was in its bags, on the ground by it, and only once", () => kept.Count != 1 ? $"{kept.Count} of them" : !kept[0].grabbable || kept[0].isInShipRoom ? "it can't be picked up there"
                : Vector3.Distance(kept[0].transform.position, home) > 60f ? $"{Vector3.Distance(kept[0].transform.position, home):0} m away" : null);
            yield return Until(() => Pegasus.All.Any(x => x.Data?.Id == id2), 10f);
            Check("the figurine wakes in the ship as the same one", () => Pegasus.All.FirstOrDefault(x => x.Data?.Id == id2) is Pegasus b && b.InShipNow && b.Data.Coat == coat2 && b.Data.Name == name2 ? null : "it didn't");
            if (again == null) yield break;
            yield return Picture("28-still-there", () => again.transform.position + Vector3.up * 1.3f, again.Yaw + 60f, 5.5f, 0.8f);
            me.TeleportPlayer(again.transform.position + again.transform.right * 2f);
            me.isInElevator = false; me.isInHangarShipRoom = false; me.isInsideFactory = false;
            yield return Wait(0.5f);
            Check("it can still be ridden", () => { Net.Act("ride", again.Id); return again.RiderPlayer == me ? null : "couldn't get on"; });
            yield return Wait(1f);
            Net.Act("off", again.Id);
            yield return Wait(1f);
            Check("then it isn't marked as staying any more", () => Store.Get(id).Stays ? "it is" : null);

            // An old jar of a pegasus that's already here (as Company R&D might bring back from an old save): paid back, no copy
            var term = Object.FindObjectOfType<Terminal>(); int credits = term.groupCredits;
            var go3 = Object.Instantiate(Jar.Item.spawnPrefab, home + Vector3.right * 3f + Vector3.up * 0.5f, Quaternion.identity, sor.propsContainer);
            var copy = go3.GetComponent<Jar>();
            copy.fallTime = 0f; copy.LoadItemSaveData(id);
            go3.GetComponent<Unity.Netcode.NetworkObject>().Spawn();
            yield return Wait(2.5f);
            Check("migrate: an old jar of a pegasus that's already here is paid back, and makes no copy", () => term.groupCredits - credits != Jar.Refund ? $"{term.groupCredits - credits} credits"
                : Pegasus.All.Count(x => x.Data?.Id == id) + Object.FindObjectsOfType<Figurine>().Count(f => f.Peg == id) != 1 ? "there are two of it" : copy != null && copy.IsSpawned ? "the jar is still there" : null);
        }
    }
}
