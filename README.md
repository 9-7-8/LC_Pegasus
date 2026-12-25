# Pegasus

A Lethal Company (v81) BepInEx mod: **a pegasus you tame and ride outdoors.** Tame a wild one, give it saddlebags, and fly your scrap from the front door to the ship. Keep it fed. When you get off, it stays there; whistle and it comes; when the ship leaves, it comes along as a figurine.

Up to 0.2.0 the mod was called **Pegasus in a Jar**, and the pegasus lived in a jar bought at the store. 0.3.0 took the jar out. The GUID (`nine78.pegasusinajar`), the DLL name, the settings file name and the Thunderstore package name (`9_7_8-PegasusInAJar`) are unchanged, so saves and settings carry over (see [Old saves](#old-saves-from-020-and-before)).

This README is for developers, modders and reviewers: what the mod does, how it works, every game method it patches, and how it has been tested.

- **Players:** [Thunderstore page](https://thunderstore.io/c/lethal-company/p/9_7_8/PegasusInAJar/). Thunderstore page text: [release/README.md](release/README.md). Changes: [release/CHANGELOG.md](release/CHANGELOG.md).
- **Wiki (spoilers):** [wiki/Home.md](wiki/Home.md).
- **Status:** 0.5.0 (the haynet calls wild pegasi; 0.4.0: public API, wild pegasi on every moon; 0.3.0 took the jar out; see [release/CHANGELOG.md](release/CHANGELOG.md)). The first human two-player play was on 0.2.0, on 2026-12-06 (taming and the figurine confirmed; a stuck-outside-the-map bug on a cave moon found and fixed for 0.3.0): see [Testing](#testing).

| | |
|---|---|
| GUID | `nine78.pegasusinajar` |
| Assembly | `PegasusInAJar.dll` (namespace `PegasusMod`), netstandard2.1 |
| Hard dependencies | BepInEx 5 (BepInExPack 5.4.2305), [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/) 1.2.0 (`evaisa.lethallib`) |
| Soft dependencies | LethalConfig (`ainavt.lc.lethalconfig`), Coroner (`com.elitemastereric.coroner`), Company R&D (`nine78.companyrnd`), Store Sections (`nine78.storesections`, 0.2.0+), ShipInventoryUpdated (`org.lethalcompanymodding.shipinventoryupdated`, 2.0.10; 0.6.22+) |
| Public API | `PegasusMod.Api` since 0.4.0: coats, tack, names, wild pegasi, events (see [Public API](#public-api-for-other-mods)) |
| Must every player have it? | Yes. It adds network prefabs (registered through LethalLib) and named messages |
| Asset bundles | None. Models are custom binary files embedded in the DLL; sounds are generated in code |

![A player gliding on a pegasus with its wings spread, high above Experimentation](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/gliding-in-game.jpg)

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/riding-in-game.jpg)

*Both were taken in the game by automatic tests. The second one used an extra light. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](CREDITS.md).*

<details>
<summary>Spoiler: every coat in one picture (part of the fun is finding them yourself)</summary>

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/coats.jpg)

*Rendered in Blender, not taken in the game. The wings are shrunk, so you can see the coats. Same model credit as above.*

</details>

## Contents

- [What it does](#what-it-does)
- [Settings](#settings)
- [How it works](#how-it-works)
- [Game methods it patches](#game-methods-it-patches)
- [Building it](#building-it)
- [Testing](#testing)
- [Known limits and compatibility](#known-limits-and-compatibility)
- [Licence and credits](#licence-and-credits)

## What it does

Two store items, one terminal command, one creature and its figurine, and one hidden legacy item:

| Thing | How it's added | What it does |
|---|---|---|
| **Saddlebag** | LethalLib shop item, `SaddlebagPrice` credits | Used on a tame pegasus, it's fitted (up to 8). Each bag holds one item, two-handed ones included. `BagKey` (default B) packs the held item, or takes the last one out with empty hands; `UnloadKey` (default U, tip "Put in ship") empties every bag onto the ship's floor when the pegasus is within 12 m of the ship. With ShipInventoryUpdated (0.6.22, `ShipInventorySupport`, all by reflection) and its chute unlocked, the host first offers each item to the ship inventory, with the chute's own checks (its blacklist, `MaxItemCount`, used up, bodies, no prefab): `ItemConverter.Convert(item, true)`, then `Inventory.Add`. An item leaves its bag (`NetworkObject.Despawn`) only once the inventory's network list has grown; after 3 s without that, or for anything it refuses or any error, the item goes onto the floor as before, so nothing is lost. At take-off (0.6.24, `Cargo.IntoShip`) the same offer is made, but the pegasus becomes a figurine at once, so whatever is still bagged goes onto the floor straight away and `Finish` despawns it from there once the inventory has it |
| **Carrot** | LethalLib shop item, `CarrotPrice` credits | Feeds a tame pegasus `CarrotFood` %, or tames a wild one at once |
| **Hay** | Terminal: `hay` or `buy hay` | Fills the haynet inside the ship (on the wall of the main room, by the file cabinet; `Haynet.At` in the ship's local space) for `HayPrice`. The net only appears once the first hay is bought for that ship; then it stays for good (saved as `Pegasus_HaynetUp`), even after the crew is fired. A full net feeds an empty pegasus completely. It's also listed in the store. It can be bought in orbit too. Since 0.6.10 hay left in the net stays through take-off and is saved with the ship (`Pegasus_HaynetHay`); being fired empties it (before, it was emptied every time the ship left) |
| **Ship homing**, **Main door homing** (0.6.19) | Terminal: `ship homing` / `main door homing` (or `door homing`), with or without `buy` | Ship-wide unlocks for the two fly-by-itself keys (`FlyUnlocks`), sold only while the host's `FlyBackToShip` / `FlyToMainEntrance` is `StorePurchase` (or `CompanyRnD`, the default since 0.6.22, without Company R&D) and not yet bought, for `FlyBackToShipPrice` / `FlyToMainEntrancePrice` (200). Listed after hay, and in the PEGASUS section with Store Sections. The host buys them, saves them with the ship in orbit (`Pegasus_FlyBackBought`, `Pegasus_FlyToDoorBought`), sends modes, prices and purchases to everyone (`Pegasus.Fly`), and forgets them when the crew is fired. Done the hay way rather than as LethalLib unlockables, since those are registered at start-up and must match on every player, while only the host's setting counts here With Company R&D and `CompanyRnD` (0.6.22; "money buys gear, scrap buys progression"), each is a one-level project added with `Api.AddUnlock` (`pegasus.shiphoming`, `pegasus.doorhoming`; tags navigation, air; section gear), turned off with `Api.TurnOff` while the host's setting is anything else (again when the host changes it), and works once `Api.GetLevel` > 0; the store doesn't sell it then. A purchase made before still counts. Without Company R&D, one warning in the log, and it's sold in the store |
| **Swift wings**, **Strong back**, **Hardy heart** (0.6.20) | Terminal: `swift wings` / `strong back` / `hardy heart`, with or without `buy` (and `pegasus` after); or Company R&D research | Ship-wide upgrades (`Upgrades`), one step each: levels from 0.6.21: at level n each is limit + (1 - limit) x keep^n (`Upgrades.AtLevel`). Swift wings = speed in the air (a multiplier on the tack speed in `Riding.Steer` while `Air`), limit 2.5, keep 5/6 (1.25x at level 1); Strong back = food use in `Care.FoodRate` (riding and idle), limit 0.2, keep 0.6 (0.68), and the `WeightEffect` in `Riding.TopSpeed`, limit 0, keep 0.5; Hardy heart = health, limit 10, keep 17/18 (1.5x), so every `Care.Hurt` takes 1/that. With Company R&D and `UpgradesFrom` = CompanyRnD (default), each is a project added with `Api.AddLevels` (maxLevel 0 = no cap; `AddUnlock` on a Company R&D without it), read with `Api.GetLevel` (`pegasus.flightspeed`, `pegasus.strongback`, `pegasus.health`; sections gear, gear, defense) and read with `IsOn` / `IsResearched`; with Store they're added and turned off (`Api.TurnOff`). Otherwise they're sold the Ship homing way: `SwiftWingsPrice` / `StrongBackPrice` / `HardyHeartPrice` (300 / 250 / 350), listed after the homing lines, saved in orbit (`Pegasus_UpgSpeed`, `Pegasus_UpgStrongBack`, `Pegasus_UpgHealth`), sent to everyone (`Pegasus.Upgrades`), forgotten when fired. A bought upgrade is level 1 and still counts if the ship later gets Company R&D |
| **Pegasus** | Network prefab (`Pegasus_Pegasus`) | The animal itself, outdoors or in the ship |
| **Old jar** | LethalLib shop item (`Pegasus_Jar`, "Pegasus jar"), removed from the store | Legacy only: kept registered so saves from 0.2.0 and older load right. Can't be bought, seen or picked up. See [Old saves](#old-saves-from-020-and-before) |
| **Pegasus figurine** | LethalLib plain item (`Items.RegisterItem`, prefab `Pegasus_Figurine`), never sold | What a tame pegasus becomes when the ship takes off (inside the ship always; outdoors with `FigurinesWhenLeaving`): a 15 % scale, still copy of it (same coat and bags) on the ship's floor. Not scrap; can be picked up and carried (tagged `PhysicsProp`, 2 lb); saved by the game like any ship item with the pegasus's number as its item data. It wakes up as the pegasus once the ship has landed and stopped moving, but only while it lies on the floor (`Figurine.OnTheFloor`: not held or pocketed, finished falling, a child of nothing, `elevatorTransform` or `propsContainer` (so not on the Company desk; one made at take-off has no parent after spawning), and not inside the facility). One placed in the cupboard (a child of a `PlaceableObjectsSurface.parentTo`) also counts, and wakes on the floor in front of it (`Figurine.InFrontOf`: 1.2 m out from the cupboard's colliders, towards the middle of `shipInnerRoomBounds`) |

- **Wild pegasi.** When the ship lands on a moon (never the Company), the host tops it up to a number of wild ones by the moon's risk level: `OnSafeMoons` (D to A and any other level, 1), `OnRiskyMoons` (S and S+, 2), `OnRiskiestMoons` (S++ and S+++, 3), unless `MoonCounts` sets that moon's number (`Wild.Count`; before 0.3.2 it was one roll for at most one). Each appears at an outdoor AI node away from the ship, hazards and the other pegasi (25 m). Jumping on it tames it with `TameChance`, plus `TameChanceAfterEachThrow` for each earlier throw; otherwise it bucks, climbs to between `ThrowHeightAtLeast` and `ThrowHeightAtMost` above the ground and throws the rider. When someone jumps on, the host also rolls `ThrowDeathChance` (10 % by default) and sends the result with the ride (`Pegasus.Deadly`, in the `Pegasus.Info` message). On the rider's own game, `Throw.LandPatch` replaces the game's fall damage for that landing (within 15 s): a deadly throw calls `DamagePlayer` with at least 100 and cause `Gravity` (so Coroner still sees a taming death); otherwise the damage is the game's own for that fall, clamped to 30 to 80 and to at most health - 1, so it always hurts and never kills. A carrot tames it outright. After a try that fails (thrown, or the rider jumped off early or came off any other way), the host sends it straight back to the spot where that ride began (`Wild.GoBack`, using `Pegasus.MountedAt`), and that spot becomes its home to wander around.
- **Riding.** Look at it and press Interact (E). Move keys steer (it turns towards where you push, then goes the way it faces; on the ground the back key walks it backwards at up to 2.5 m/s, facing where you look, since 0.6.9: built, not run in the game yet), Jump takes off and climbs, Sprint sinks (Crouch until 0.6.18; since 0.6.19 Crouch does nothing while riding); E gets off near the ground. For the whole ride, `RideTips` writes the keys into the game's own top-right control tips (`HUDManager.ChangeControlTipMultiple`): "Take off / rise", "Sink / land", "Get off" (or only "Jump off while it's low" on a bucking wild one), then the saddlebag keys, then the held item's own tips as far as the lines go. Keys are read from the player's `Jump`, `Crouch` and `Interact` bindings (`InputAction.GetBindingDisplayString`, keyboard or gamepad by `localPlayerUsingController`), so rebinds show; the "Ride" and "Jump on" hover prompts use the same. The tips are re-applied if something else overwrites them, and handed back to the held item (`SetControlTipsForItem`) or cleared on dismount. Top speed is a running player's (`movementSpeed` x 2.25 x `Speed`), slowed by the rider's carry weight plus the bags' weight, at `WeightEffect` of the player's own slowdown. Acceleration and braking use the `SecondsTo...` settings; it can hover. Dive and climb momentum (0.6.23, `Riding.Momentum`): in the air, the speed is `Pegasus.Momentum` instead of the cruise top speed. Each frame the sine of the flight path's angle (from `Vel`) adds `DiveAcceleration` x tack x sine when diving (no cap; not in a tired glide), takes `ClimbDeceleration` x sine when climbing (floor: `min(cruise, player.movementSpeed)`), and otherwise moves it towards cruise at `LevelFlightEase`. The fly-by-itself flights and the ground use cruise, and `Riding.Bleed` brings anything faster down within about a second (a skid on landing). After a hit (actual speed under 70 % of the wanted one) momentum drops to match. `FlyStep` moves in sub-steps of at most `MostStep` (1 m), each with its own sweep and landing check; remote games extrapolate at the last `Vel` and ease out the error, snapping only beyond 12 m + half a second's travel. Flying (hovering included) uses stamina (`FlyingSeconds`); with none left, too hungry, or dying, it glides down. Height is capped at `MaxHeight` above the highest outdoor AI node, and it slows and turns back near the moon's edges.
- **Standing still (0.6.3, `PegIdle`, `IdleAnimations`).** With nobody on it, on the ground and not moving, procedural bone turns are layered on the `idle` clip after `PegAnim` has posed the bones (no new clips; the model's clips are the ones `tools/clips.py` makes). Bones: neck `b:Bone.002` and `b:Bone.013` and head `b:Bone.003` (head held up: the neck lifts 6 and 8 degrees, the head tips back down 8, so the head sits about 8 cm higher; looking around up to 40 degrees each way and 8 up or 6 down; head shakes), ears `b:Bone.004` (flicks), tail `b:Bone.006` to `.009` (a swish that runs down it), hind legs `b:Bone.020`/`.021` and `.027`/`.028` (resting one, hoof on its toe), belly `b:Bone.012` (breathing, scaled up to 2.5 %), wings `w:Bone.002`/`.018` and `w:Bone.003`/`.019` (lifted a few degrees and shivered, then folded). Now and then it plays the `graze` clip for 6 to 10 s (once per 45 s slot at most, half the slots, or 90 % below 30 % food; never in the ship, at the Company or in the air), with the head moves faded off. Looking around, head shakes, resting a leg, grazing and the wings are drawn from a hash of the NetworkObjectId, the move and a time slot of `NetworkManager.ServerTime` (shared by every game, nothing sent); breathing and the ear and tail flicks use each game's own random numbers. Everything fades in over 1 s and out over 0.25 s when someone gets on, it moves, takes off, bucks or dies, so nothing fights the riding clips. When nobody can see it, only the fade weights change. Until 0.6.2, `Mind` switched a waiting pegasus to `graze` after 3 s and left it there, head down, for as long as it stood (and only on the host's game).
- **Staying put.** When a tame pegasus's rider gets off (or is taken off), the host sets its spot (`Mind.Settle` sets `Pegasus.Home`): where it stands, or the ground right below if it's in the air, moved to the nearest reachable place if that's outside the map (`Area.Lost` / `Area.Spot`) and to the nearest safe one if it's in a hazard. It stands there and doesn't wander. The rider sees "It'll stay here. Whistle for it : [K]". A tame one only leaves its spot to eat (below), then walks back. The same applies in the ship: it never walks out by itself unless it's starving.
- **Fly to the main entrance (0.6.19, `ReturnHome`, `FlyToMainEntranceKey` J).** The main entrance is the `EntranceTeleport` with `isEntranceToBuilding` and `entranceId` 0; its `entrancePoint` (where players come out, facing away from the door) gives the door and the way out. It lands on the first clear ground 5, 7, 9 or 3.5 m out. The flight is the fly back's Fly leg (cruise 10 m above the ground ahead, up over anything in the way), coming down to 3 m as it nears, then a Land leg that sinks onto the spot; on the ground within 4 m it has arrived. No entrance (the Company): "There's no main entrance here" and it doesn't fly. Not from inside the ship or the facility. Both keys are gated by `FlyUnlocks.Allowed` (see the Ship homing row above); the ride tip shows only the keys that work, on one line when both do.
- **Whistle.** `WhistleKey` (K) on the local player's game (`WhistleKey.Tick`, read with the Input System; not while riding or dead; at most once every 2 s) sends `whistle` to the host, outdoors or in the ship after landing only; inside the facility the player sees "Your pegasus can't hear you in here". The host (`Net.Whistle`) plays a two-note whistle at the player for everyone (`Pegasus.Whistle` message, heard up to 60 m) and sends every tame, living, unridden pegasus within `WhistleRange` (150 m) to the player (`Mind.Come`): about 2.5 m in front of them, or 60 degrees to either side or behind if a linecast is blocked, else where they stand; on foot if a NavMesh path exists, otherwise flying. Where it arrives becomes its spot.
- **Starving.** At 2 % food or less (`Mind.Starving`), a tame pegasus with no rider that can't graze where it stands (in the ship, at the Company, in the air or in a hazard) goes to eat (`Mind.FindFood`): to the haynet if it has hay, otherwise to a safe, reachable NavMesh point outdoors within 60 m (from inside the ship, near the door first, `Haynet.OutsideDoor`). It grazes there until 30 % food (or 180 s), then walks back to its spot. At the Company with no hay it waits and tries again every 5 s.
- **Taking off.** A postfix on `StartOfRound.ShipLeave` (every game runs it, including the automatic leave at midnight or when everyone dies) has the host run `Figurine.TakeOff`: every tame, living pegasus inside the ship becomes a figurine where it stands, and with `FigurinesWhenLeaving` on (default), every other tame one becomes a figurine on a clear spot of the ship's floor (`Cargo.ShipSpots`), except at the Company with Company R&D, where they stay outdoors instead. For each one, its rider is let off (the fall can't kill: see Falls), its bags are unloaded onto the ship's floor as if U had been pressed (`Cargo.IntoShip`), and a `Figurine` is spawned under `elevatorTransform` (like the game's own ship items) before the pegasus is despawned. If any came from outdoors, everyone sees "Your pegasus is a figurine in the ship until it lands" (`Pegasus.Away`). Each frame, `Figurine.Tick` (host) wakes every figurine lying on the floor (`OnTheFloor`) with `Net.LetOut` once `shipHasLanded` is true (set at the end of the game's landing sequence), the ship isn't leaving, and `elevatorTransform` hasn't moved for 1 s. The pegasus keeps its number, name, coat, bags, food, health and stamina, and its spot is where it woke. Wild, dying and dead pegasi aren't turned into figurines. Being fired loses figurines with the rest of the ship's items; a team wipe keeps them (they aren't scrap).
- **The haynet calls wild ones (0.5.0, `HaynetCallsWildOnes`, on).** Every 2 s while a wild pegasus waits or walks with no rider, the host checks `Haynet.Calls`: the net is up with hay in it, the ship has landed and isn't leaving, it isn't the Company, the pegasus isn't dying, ridden or being thrown, hasn't eaten from the net before (`Mind.AteHay`, never reset for that pegasus), and a safe spot by the net can be found. Then it goes to the net from anywhere on the moon (`Mind`'s GoEat, with no distance limit), eats once (`Haynet.WildMeal`, a quarter of a full net), and that meal counts as one more taming try (`Tries + 1`, so `TameChanceAfterEachThrow` more). It stays wild, its home becomes the NavMesh spot just outside the ship's door (`Haynet.Outside`), and it walks back there and waits. Wild pegasi always have full food, so the call doesn't depend on hunger.
- **Wild ones wander.** With no rider, the host moves a wild one: it wanders up to `Distance` from where it was found, goes back exactly there every `ReturnAfterAtLeast` to `ReturnAfterAtMost` seconds and waits there 10 s (`Mind.WaitAtHome`). Both wild and tame ones avoid water, quicksand, deadly or "send back" triggers, cliff edges and places with no ground below, keeping 1.5 m from them; flood water is re-checked during the day. If a spot is in a hazard, it hovers 2 m above it.
- **Staying inside the map.** On cave moons (like Crystallum) the outdoor area is a cave inside a bigger box. A pegasus with no rider only picks places players can reach (`Area.Reachable`, `Area.Fits`), only passes through things towards such a place when stuck, and if it's somewhere players can't reach (`Area.Lost`) for 15 s (`Area.RescueAfter`), `Pegasus.Rescue` puts it back at its spot or the nearest outdoor AI node with room. `Area.Lost` counts a place as lost when it's outside the moon's box, has rock between it and the ground below, or has none of the moon's navmesh within 20 m and in sight; moons without monsters (`spawnEnemiesAndScrap` off, like the Company) have little navmesh, so there only the box and the ground checks count (`Area.NavChecks`).
- **Hunger and health.** Food and health run from 0 to 100 %. Riding uses `RidingHunger` per minute (doubling at 200 lb of load), idling in the air or at the Company `IdleHunger`; on the ground outdoors with no rider it grazes `GrazingPerTrip` spread over a trip (never in the ship or at the Company, where it loses `IdleHunger`); it walks to the haynet to eat below 90 % food when the net is within 30 m of it and of its spot (`Haynet.Wants`). At 0 % food nobody can ride it. Damage to its rider also hurts it (hits from other players only with `CrewCanHurtIt`). It heals `HealingPerMinute` while more than half fed. At 0 health it glides down, lands its rider safely and dies for good; its bags and cargo stay where it died.
- **Lightning.** In stormy weather, it can be targeted when its rider holds metal scrap or there is metal scrap in its bags (non-scrap metal in bags is ignored). The game's own warning, timing and strike are used; a strike that lands within 3.5 m of its back takes `LightningDamage` %. A roof or rock above takes the strike instead.
- **Falls.** `Throw.LandPatch` (a prefix on `PlayerControllerB.PlayerHitGroundEffects`) replaces the game's fall damage for the first landing within 15 s of coming off a pegasus in the air. A wild one's throw uses the host's `ThrowDeathChance` roll (above). Any other way off in the air (`Riding.Off` when the pegasus isn't low enough: something took the rider off, the ship took off, a wild ride ended early) calls `Throw.Fall`: the game's own damage for that fall, at most 80 and at most health - 1, so it never kills (`Throw.Damage(..., soft: true)`).
- **Scan.** For 5 s after a scan, every tame pegasus on the map gets a marker with its name, distance, food and health (wild ones are left out). Only while the scanning player isn't inside the facility (`isInsideFactory`): before 0.3.0, markers showed through the facility's walls.
- **On-screen text.** Drawn with uGUI and TextMeshPro on a screen-space canvas, in the game's terminal font (copied at runtime from `Terminal.screenText.textComponent.font`; no font is shipped), one orange tint (`Hud.Orange`, the same as Company R&D's), a near-black riding panel with a 2 px orange edge on the right edge of the screen (below the game's control tips, clear of the item slots) holding the stamina bar and the food and health line, square edges, no shadows. Status lines and scan markers are in capitals; messages are in sentence case. Crosshair prompts use the game's own `cursorTip`, and the riding keys the game's own control tips. Up to 0.1.3 this was IMGUI, which drew in Unity's default font.
- **Coats and names.** Each pegasus gets a name from a fixed list and a random coat number; its colours (bay, dapple grey, spotted, pinto, "magical" and others) are derived deterministically from that number. The coats are locked: a number must always look the same, because saves keep only the number. Since 0.6.13, `Store.New` gives 3% of new pegasi `Coat.PureBlack` (-2100000001) and 3% `Coat.PureWhite` (-2100000002) (`Coat.Pick`): numbers below every hand-made coat's (`CustomCoats.NumberOf` gives -1 to -2,000,000,000), so no existing number changed; `Coat.PureAt` paints them, and `Model.Look` doesn't send them to `Missing`. A pre-0.6.13 game shows a made-up coat for them. Tested: `tools/coat_preview check` (locked hash unchanged, both coats one colour all over), and the features self-test photographs both (`20-coat--2100000001`, `20-coat--2100000002`); not yet run in the game.
- **Leaving.** With `FigurinesWhenLeaving` off, a pegasus left outdoors when the ship leaves is gone for good, with any cargo dropped where it stood (`Net.LeaveBehind`, on `ShipHasLeft` and before `DespawnPropsAtEndOfRound`). With Company R&D installed, pegasi left at the Company stay there instead, and are fed (see [Integrations](#integrations)).

## Settings

BepInEx config `BepInEx/config/nine78.pegasusinajar.cfg` (the old file name is kept, so settings carry over from Pegasus in a Jar), 43 settings. This table is generated from the `Bind` calls in [`Cfg.cs`](src/Pegasus/Cfg.cs). The saddlebag and carrot prices are read once, when the items are registered (restart after changing them); the hay price is read each time hay is bought. Settings are not synced over the network: each game reads its own file. Things the host decides (hunger, health, wild spawns, taming, throws, wandering, figurines when leaving, whistle range, hay price) use the host's values; riding physics (`Riding` section) runs on the rider's game and uses theirs; keys, volume and `IdleAnimations` are per player.

On its first start, 0.3.0 removes the jar's old settings (`Jar` / `Price`, `NewJarsHaveAPegasus`, `PutAwayWhenLeaving`, and `Wandering` / `WaitAtJar`) from the file: BepInEx keeps unknown entries as "orphans" and writes them back, so `Cfg.ForgetOldSettings` removes them from `ConfigFile.OrphanedEntries` and saves. The old `Jar` / `Price` is read first (`Cfg.OldJarPrice`, 120 if absent) for refunds.

| Section | Key | Type | Default | Range | What it does |
|---|---|---|---|---|---|
| Tame pegasi | `FigurinesWhenLeaving` | bool | `true` |  | When the ship takes off, every tame pegasus that isn't on board becomes a little figurine on the ship's floor, and wakes up again once the ship has landed. One inside the ship always does, with this on or off. With it off, any left outdoors are left behind for good. At the Company with Company R&D installed, one left outdoors stays there instead, and is fed while you're away. |
| Tame pegasi | `WhistleKey` | Key | `K` |  | The key that whistles for your tame pegasi: every one that can hear you comes to you, and then stays there. Only outdoors or in the ship, not inside the facility. Each player can choose their own. |
| Tame pegasi | `FlyBackToShip` | FlyAccess | `CompanyRnD` | CompanyRnD, StorePurchase, On, Off | Whether the fly back key (H) works: only once Ship homing is researched with Company R&D (StorePurchase without Company R&D), only once it's bought, always, or never. The host's setting counts. |
| Tame pegasi | `FlyBackToShipPrice` | int | `200` | 0 to 10000 | What Ship homing costs. |
| Tame pegasi | `FlyToMainEntranceKey` | Key | `J` |  | While riding outdoors: it flies you to the main entrance and lands in front of the door. Each player's own. |
| Tame pegasi | `FlyToMainEntrance` | FlyAccess | `CompanyRnD` | CompanyRnD, StorePurchase, On, Off | The same for the main entrance key, with Main door homing. |
| Tame pegasi | `FlyToMainEntrancePrice` | int | `200` | 0 to 10000 | What Main door homing costs. |
| Upgrades | `SwiftWingsPrice` | int | `300` | 0 to 10000 | What Swift wings costs in the store (flies 25% faster), when the upgrades are sold there. The host's price applies. |
| Upgrades | `StrongBackPrice` | int | `250` | 0 to 10000 | What Strong back costs (eats a third less; weight slows it half as much). |
| Upgrades | `HardyHeartPrice` | int | `350` | 0 to 10000 | What Hardy heart costs (50% more health). |
| Tame pegasi | `WhistleRange` | float | `150` | 10 to 1000 | How far away a tame pegasus can hear your whistle (m). |
| Riding | `Speed` | float | `1` | 0.1 to 5 | How fast it goes, compared with a running player who isn't carrying anything. It's the same on the ground and in the air. |
| Riding | `WeightEffect` | float | `0.25` | 0 to 2 | How much weight slows it, compared with how much it slows a player. 0.25 = a quarter as much, so 105 lb leaves it at 80% speed. |
| Riding | `SecondsToFullSpeed` | float | `1.5` | 0.1 to 10 | How long it takes to reach full speed. |
| Riding | `SecondsToStopOnGround` | float | `1.5` | 0.1 to 10 | How long it takes to stop from full speed on the ground. |
| Riding | `SecondsToStopInAir` | float | `3.5` | 0.1 to 20 | How long it takes to stop from full speed in the air, before it hovers. |
| Riding | `TurnOnGround` | float | `120` | 10 to 720 | How fast it turns on the ground, in degrees a second. |
| Riding | `TurnInAir` | float | `75` | 10 to 720 | How fast it turns in the air, in degrees a second. |
| Riding | `ClimbSpeed` | float | `0.6` | 0.1 to 2 | How fast it rises and sinks, compared with how fast it goes forwards. |
| Riding | `DiveAcceleration` | float | `4` | 0 to 30 | How fast it picks up speed diving (m/s each second), going straight down; less the shallower the dive. There's no top speed going down. Swift wings make it more. 0 = diving doesn't speed it up. Each rider's own setting applies to their ride. |
| Riding | `ClimbDeceleration` | float | `4` | 0 to 30 | How fast it loses speed climbing (m/s each second), going straight up; less the shallower the climb. It never goes slower than the rider's walking speed. 0 = climbing doesn't slow it. |
| Riding | `LevelFlightEase` | float | `2` | 0.1 to 30 | How fast it goes back to its normal speed in level flight or hovering, after a dive or a climb (m/s each second). The fly-by-itself flights (H, J) always go at the normal speed. |
| Riding | `FlyingSeconds` | float | `90` | 1 to 3600 | How long it can stay in the air, including hovering. When it runs out, it glides down. |
| Riding | `RestSeconds` | float | `30` | 1 to 3600 | How long it takes to get all its stamina back on the ground. |
| Riding | `MaxHeight` | float | `60` | 5 to 300 | How far above the highest outdoor monster point on the moon it can fly (m). |
| Saddlebags | `SaddlebagPrice` | int | `60` | 0 to 10000 | What a saddlebag costs in the store. Restart the game after changing it. |
| Saddlebags | `BagKey` | Key | `B` |  | The key that puts what you're holding in a saddlebag. With empty hands, it takes the last item out. Each player can choose their own. |
| Saddlebags | `UnloadKey` | Key | `U` |  | The key that puts everything in the saddlebags in the ship, when the pegasus is close to it: onto the floor, or with ShipInventoryUpdated (once the ship has its chute) into the ship inventory. Each player can choose their own. |
| Company R&D | `TamingUnlockedBy` | TamingUnlock | `Free` | Free, CompanyRnD | With Company R&D installed: CompanyRnD = nobody can tame a wild pegasus (ride it or feed it a carrot) until the crew has researched Pegasus taming; Free = anyone can tame from the start. Without Company R&D it's always free. The host's setting applies to everyone. |
| Company R&D | `SaddlebagSoldBy` | BagSale | `Store` | Store, CompanyRnD | With Company R&D installed: CompanyRnD = saddlebags are a research project (after Pegasus taming), then each player buys them in CRD STORE and the game's store doesn't sell them; Store = the game's store sells them. Without Company R&D they're always in the store. The host's setting applies to everyone. |
| Company R&D | `UpgradesFrom` | UpgradeSale | `CompanyRnD` | CompanyRnD, Store | The three upgrades: CompanyRnD = with Company R&D installed, each is a research project paid in scrap and the store doesn't sell them; Store = sold in the terminal store. Without Company R&D they're always in the store (one log warning while this says CompanyRnD). The host's setting applies to everyone. Restart after changing it. |
| Food and health | `RidingHunger` | float | `12` | 0 to 100 | How much of its food it uses each minute while it's being ridden with no weight (%). It's twice as much at 200 lb, and keeps going up after that. |
| Food and health | `IdleHunger` | float | `2` | 0 to 100 | How much of its food it uses each minute when nobody is riding it and it can't graze: in the air, or at the Company (%). |
| Food and health | `GrazingPerTrip` | float | `50` | 0 to 1000 | How much food it would get from grazing for a whole trip, after its normal hunger (%). It grazes when nobody is riding it and it's on the ground, but never at the Company. |
| Food and health | `HayPrice` | int | `50` | 0 to 10000 | What it costs to fill the haynet. A full net can feed an empty pegasus completely, or be shared. |
| Food and health | `HaynetCallsWildOnes` | bool | `true` | | Hay in the haynet calls each wild pegasus on the moon once: it comes for one meal (a quarter of a full net), which counts as one more taming try, then waits just outside the ship's door. |
| Food and health | `CarrotPrice` | int | `30` | 0 to 10000 | What a carrot costs in the store. Restart the game after changing it. |
| Food and health | `CarrotFood` | float | `10` | 0 to 100 | How much food a carrot gives a tame pegasus (%). It tames a wild one instead. |
| Food and health | `HealingPerMinute` | float | `5` | 0 to 100 | How much health it gets back each minute when it's more than half full (%). |
| Food and health | `LightningDamage` | float | `80` | 0 to 100 | How much health lightning takes when it strikes the pegasus (%). Anyone close by is hurt or killed by it as usual. |
| Food and health | `CrewCanHurtIt` | bool | `false` |  | Hits from other players on its rider hurt it too. |
| Wild pegasi | `OnSafeMoons` | int | `1` | 0 to 10 | How many wild pegasi wait on a moon with risk level D, C, B or A, every time you land (never at the Company). Moons with a risk level of their own count as these. |
| Wild pegasi | `OnRiskyMoons` | int | `2` | 0 to 10 | How many wait on a moon with risk level S or S+. |
| Wild pegasi | `OnRiskiestMoons` | int | `3` | 0 to 10 | How many wait on a moon with risk level S++ or S+++. |
| Wild pegasi | `MoonCounts` | string | `""` |  | Your own numbers for some moons, which replace the ones above. For example: Experimentation:2, March:0 |
| Wild pegasi | `TameChance` | float | `25` | 0 to 100 | The chance that jumping on a wild one tames it the first time (%). |
| Wild pegasi | `TameChanceAfterEachThrow` | float | `15` | 0 to 100 | How much that chance goes up each time it throws someone off (%). Jumping off early doesn't change it. |
| Wild pegasi | `ThrowHeightAtLeast` | float | `18` | 0 to 100 | The lowest it climbs before it throws its rider off (m). The fall always hurts, from any height, but only ThrowDeathChance decides whether it kills. |
| Wild pegasi | `ThrowHeightAtMost` | float | `34` | 0 to 100 | The highest it climbs before it throws its rider off (m). |
| Wild pegasi | `ThrowDeathChance` | float | `10` | 0 to 100 | The chance that being thrown off kills the rider (%). The host rolls it once for each throw, so it's the same for everyone. Otherwise the landing hurts like a bad fall (30 to 80 health), but always leaves them alive. 0 = a throw never kills, 100 = it always does. |
| Sounds | `Volume` | float | `0.6` | 0 to 1 | How loud its sounds are. 0 turns them off. Each player can choose their own, and monsters can't hear them. |
| Looks | `IdleAnimations` | bool | `true` |  | While it stands still with nobody on it, it holds its head up and looks around, flicks its ears and tail, breathes, rests a hind leg, and now and then grazes, shakes its head or settles its wings. Off = it just stands. Each player can choose their own; the occasional moves are timed the same way on every game, so everyone who has it on sees the same ones. |
| Wandering | `Distance` | float | `40` | 2 to 200 | How far a wild pegasus wanders from where it was found, in any direction (m). Tame ones don't wander: they stay where you got off. |
| Wandering | `ReturnAfterAtLeast` | float | `60` | 5 to 3600 | The shortest time before a wild pegasus goes back to where it was found (seconds). |
| Wandering | `ReturnAfterAtMost` | float | `180` | 5 to 3600 | The longest time before a wild pegasus goes back to where it was found (seconds). |

## How it works

### Authority

The **host** owns every pegasus's data and decides everything that matters: who rides, what's in each saddlebag, food, health, taming, deaths and saving. **Movement** belongs to whoever is riding (the rider's game simulates it and sends its state); with no rider, the host moves it. Every other game interpolates towards the last state it heard. Clients send requests; the host validates them (distance, who is riding, whether it's wild, dying and so on) before acting.

### Files

Everything is in one namespace, `PegasusMod`; the folders group the files by feature. Each file holds one class (or one part of a `partial` class) with one job.

| File | Job |
|---|---|
| [`Plugin.cs`](src/Pegasus/Plugin.cs) | BepInEx entry point. `Awake` binds settings, reads the old jar price and removes the old jar settings, registers with LethalConfig and Coroner if present, loads models, registers the network prefabs and items (the legacy jar too), applies every Harmony patch with `PatchAll`, and creates a hidden `DontDestroyOnLoad` runner object with the `Hud` |
| [`Cfg.cs`](src/Pegasus/Cfg.cs) | `Cfg`: every setting (`Plugin.C`) |
| **`Creature/`** | **One pegasus outdoors** |
| [`Pegasus.cs`](src/Pegasus/Creature/Pegasus.cs) | `Pegasus`: its state, starting and ending, the frame update, following the state it hears from others, messages and sounds for what changed, animations and beats |
| [`PegasusBody.cs`](src/Pegasus/Creature/PegasusBody.cs) | `Pegasus` (second part): movement, collision of its whole body against walls, the ground under it, landing, the moon's limits |
| [`Mind.cs`](src/Pegasus/Creature/Mind.cs) | `Mind`: host-side behaviour with no rider: a tame one staying at its spot (`Settle`), coming to a whistle (`Come`), going to eat and finding food when starving (`FindFood`); a wild one wandering and going home; staying out of hazards |
| [`Area.cs`](src/Pegasus/Creature/Area.cs) | `Area`: the moon's limits from its outdoor AI nodes and the ship |
| [`Hazard.cs`](src/Pegasus/Creature/Hazard.cs) | Finding water, quicksand, deadly triggers and edges, and the checks `Mind` uses so it never wanders into them |
| [`Findable.cs`](src/Pegasus/Creature/Findable.cs) | Clears LethalLib's `HideAndDontSave` flag on spawned copies so `FindObjectsOfType` sees them (pegasus, figurine, goods and legacy jar prefabs) |
| **`Care/`** | **Food, health, taming and weather** |
| [`Care.cs`](src/Pegasus/Care/Care.cs) | `Care`: hunger, grazing, healing, damage, death, and the patches that pass a rider's hits on to the pegasus |
| [`Upgrades.cs`](src/Pegasus/Care/Upgrades.cs) | The three ship-wide upgrades (0.6.20): Company R&D research or store purchases, saving, the terminal words |
| [`Haynet.cs`](src/Pegasus/Care/Haynet.cs) | `Haynet`: the net inside the ship by the file cabinet, the terminal command and store line |
| [`Wild.cs`](src/Pegasus/Care/Wild.cs) | Spawning wild ones, taming, bucking, climbing and throwing, going back to where a failed ride began |
| [`Storm.cs`](src/Pegasus/Care/Storm.cs) | Lightning on pegasi and their bags; `Fox` (the kidnapper fox pulls its target off the pegasus) |
| **`Riding/`** | **The rider's side** |
| [`Riding.cs`](src/Pegasus/Riding/Riding.cs) | Reading input, steering, getting on and off (including finding gentle ground to step off onto), keeping the rider in the seat, the seated pose, interaction prompts |
| [`Cargo.cs`](src/Pegasus/Riding/Cargo.cs) | Saddlebag contents: packing, taking out, unloading into the ship (with scrap credited to the player), dropping everything, weight |
| [`Throw.cs`](src/Pegasus/Riding/Throw.cs) | The landing after coming off in the air: a wild one's throw carries out the host's death roll; any other fall can't kill |
| [`WhistleKey.cs`](src/Pegasus/Riding/WhistleKey.cs) | The whistle key on the local player's game (new in 0.3.0) |
| **`Items/`** | **Things you buy and carry** |
| [`Jar.cs`](src/Pegasus/Items/Jar.cs) | **Legacy only (since 0.3.0).** The old jar, still registered as a hidden shop item so old saves load right; refunds each loaded jar and turns a full one into a figurine (`Migrate`); `Terminal.Start` postfix takes it out of the store |
| [`Goods.cs`](src/Pegasus/Items/Goods.cs) | Base class for used-up items, plus `Saddlebag` and `Carrot` |
| [`Figurine.cs`](src/Pegasus/Items/Figurine.cs) | The figurine a tame pegasus becomes when the ship takes off (`TakeOff`), and waking it up once the ship has landed and stopped (`Tick`, `Wake`). Borrows the pickle jar's icon and sounds for our items once the game's items exist (`Borrow`) |
| **`Network/`** | **Messages, saving and the round** |
| [`Net.cs`](src/Pegasus/Network/Net.cs) | `Net`: the named messages, reading and sending them, and asking the host to act |
| [`NetHost.cs`](src/Pegasus/Network/NetHost.cs) | `Net` (second part): the host's request handler, `LetOut`, `Whistle`, `SayFigurines`, `LeaveBehind` |
| [`PegData.cs`](src/Pegasus/Network/PegData.cs) | One pegasus's saved details |
| [`Store.cs`](src/Pegasus/Network/Store.cs) | The host's list of every pegasus, and saving and loading it |
| [`RoundPatches.cs`](src/Pegasus/Network/RoundPatches.cs) | Lobby, landing, taking off, leaving, being fired and saving hooks |
| **`Display/`** | **What you see and hear** |
| [`Model.cs`](src/Pegasus/Display/Model.cs) | Loads `pegasus.bytes` (format described in `tools/export.py`), builds skinned meshes, hangs saddlebags from bones, and applies coats (texture painted on a worker thread, applied on the main thread) |
| [`PegAnim.cs`](src/Pegasus/Display/PegAnim.cs) | Plays and cross-fades the animation clips on one pegasus, then lets `PegIdle` turn bones on top |
| [`PegIdle.cs`](src/Pegasus/Display/PegIdle.cs) | The idle moves (0.6.3) while it stands still with nobody on it: procedural bone turns layered on the `idle` clip in `LateUpdate`, plus short `graze` bouts; the occasional moves are planned from the NetworkObjectId and the network clock |
| [`Shapes.cs`](src/Pegasus/Display/Shapes.cs) | Small models made of plain-coloured parts (saddlebag, carrot, haynet) |
| [`Sounds.cs`](src/Pegasus/Display/Sounds.cs) | Every sound is synthesised at start-up from a fixed seed; they play through the game's sound-effects volume and are not audible to enemies |
| [`Hud.cs`](src/Pegasus/Display/Hud.cs) | uGUI + TextMeshPro in the terminal font: stamina bar, food and health line, short messages, scan markers |
| [`RideTips.cs`](src/Pegasus/Display/RideTips.cs) | The riding keys in the game's control tips for the whole ride, with the player's own bindings |
| **`Coats/`** | **The coat painter.** Nothing here uses Unity, so `tools/coat_preview` compiles the same files outside the game |
| [`Coat.cs`](src/Pegasus/Coats/Coat.cs) | One coat from its number: colour, dilution, pattern, markings, and painting the texture |
| [`CoatMap.cs`](src/Pegasus/Coats/CoatMap.cs) | Where each texture pixel is on the body, and which part it's on |
| [`BodyNoise.cs`](src/Pegasus/Coats/BodyNoise.cs) | Noise from a place on the body, so patterns cross the texture's seams |
| **`Compat/`** | **Other mods** |
| [`CompanyStay.cs`](src/Pegasus/Compat/CompanyStay.cs) | Company R&D integration (pegasi kept at the Company, fed while you're away) |
| [`CoronerSupport.cs`](src/Pegasus/Compat/CoronerSupport.cs), [`LethalConfigSupport.cs`](src/Pegasus/Compat/LethalConfigSupport.cs) | Soft integrations |
| [`StoreSectionsSupport.cs`](src/Pegasus/Compat/StoreSectionsSupport.cs) | Store Sections (0.6.4, soft): `Api.AddSection("PEGASUS", "PEGASUS", 610)` (after FUN, before Silver Bars at 620; 0.6.5) and `Api.SetSection` for the Saddlebag, the Carrot, the hay line, the Pegasus jar and the Pegasus figurine (0.6.6) (`Hay (fills the haynet)`, which Store Sections 0.2.0 sorts too), by reflection in `Awake`. Older Store Sections: nothing changes |
| **`SelfTest/`** | The in-game test driver. **Compiled only in Debug** (see [Building it](#building-it)). `SelfTest.cs` (driver and the basics), `SelfTestBench`, `SelfTestCare`, `SelfTestDepart` (leaving, figurines, being fired), `SelfTestFeatures`, `SelfTestHazard`, `SelfTestReload`, `SelfTestUi`, and new in 0.3.0: `SelfTestTame` (the whistle, falls that can't kill, the scan only outdoors), `SelfTestIdle` (0.6.3, part of features: the idle moves on, head higher, blended out on mount and back after), `SelfTestMigrate` (loading old jars: refund and figurine) and `SelfTestProbe` (`--pegasus-probe`: measures the inside of the ship). `SelfTestPegIdle` (`--peg-idle-test`, log prefix `PEGIDLE`): on a moon someone else's harness has landed on, puts a tame pegasus outdoors with no rider, watches it 60 s through its own small camera and logs each idle move as it starts; passes with 3+ kinds, the head up most of the time, no exceptions, and the moves gone within 0.5 s of getting on (if the local player is alive) and of walking off; then takes the pegasus away. Results also in `BepInEx/Pegasus-idle-test.txt`. `SelfTestDrop` (jars landing on items) was removed with the jar |

### Flow

1. **Load** (`Plugin.Awake`): settings (the old jar price is read, then the old jar settings are removed), integrations, models, prefabs `Pegasus_Pegasus`, `Pegasus_Jar` (legacy), `Pegasus_Figurine`, `Pegasus_Saddlebag`, `Pegasus_Carrot` (LethalLib `NetworkPrefabs`), items (LethalLib `Items.RegisterShopItem`, and `Items.RegisterItem` for the figurine), Harmony. The jar keeps its place as a shop item so the game's item indices in old saves don't shift.
2. **Lobby** (`StartOfRound.Awake` prefix): clears the live list; the host loads `Store` from the save file *before* the ship's items load, so figurines (and old jars) can be told which pegasus they are. `StartOfRound.Start` postfix: registers the named-message handlers, borrows the pickle jar's icon and sounds, builds this game's haynet inside the ship (shown only if the host's save says it's up; a client asks the host with `askhay`). Each terminal's `Start` postfix takes the old jar out of the store. A loaded old jar refunds and migrates itself about 1 s after it spawns (host).
3. **Landing** (`StartOfRound.OnShipLandedMiscEvents` postfix): works out the moon's limits, clears the hazard cache, and the host lets out the moon's wild pegasi. With Company R&D at the Company, pegasi that stayed there are let out again once Company R&D has restored its items (its `Api.StorageRestored` event, Company R&D 0.18.0+; with an older one, about 3.5 s after the level loads), at 100 % food.
4. **Round:** the rider's game steers; the host runs staying put, wandering, whistles, hunger and finding food, health, taming and the haynet, and handles requests. Clients ask for the details of any pegasus or figurine they haven't heard about (`ask`, `askjar`).
5. **Taking off** (`StartOfRound.ShipLeave` postfix): the host turns tame pegasi into figurines (`Figurine.TakeOff`, see above).
6. **Leaving** (`StartOfRound.ShipHasLeft` postfix, and `RoundManager.DespawnPropsAtEndOfRound` prefix): the haynet keeps its hay (since 0.6.10); the host runs `LeaveBehind` on any pegasus still outdoors (wild ones, or tame ones with `FigurinesWhenLeaving` off): at the Company with Company R&D, pegasi are remembered (`Stays`, with their spot); anywhere else they're removed from `Store`. Riders are dismounted, cargo dropped, and the network objects despawned.
7. **Save** (`GameNetworkManager.SaveGame` prefix, host only): only in orbit (`inShipPhase`), because the game only saves the ship's items then. It writes `Store` without pruning it (since 0.3.0: a figurine can be somewhere the host can't see, such as ShipInventory's chute, and would come back as a stranger). A save during a visit is skipped on purpose, so after a crash or quit everything goes back to the last orbit save.
8. **Fired** (`StartOfRound.playersFiredGameOver` prefix and `StartOfRound.ResetShip` postfix, host): the game throws out the ship's items, figurines included, so `ResetShip` forgets every pegasus that isn't live outdoors, except ones kept at the Company when Company R&D's `Getting fired / KeepScrap` keeps stored items; the ones staying at the Company are dropped when it doesn't (Company R&D's `Api.StorageFired` event from 0.18.0; with an older one, our own `playersFiredGameOver` prefix). The haynet stays up (once hay has been bought it stays for good), but every game empties its hay (`Haynet.Fired`, 0.6.10) and the host saves that.

### Saving

ES3 keys in the current save file, written by the host:

| Key | Value |
|---|---|
| `Pegasus_Pegasi` | JSON list of `PegData`: `Id`, `Name`, `Coat`, `Stamina`, `Food`, `Health`, `Bags`, `Wild`, `Tries`, `Stays`, `Kept`, `X`, `Y`, `Z`, `Yaw` |
| `Pegasus_NextId` | The next pegasus number |
| `Pegasus_HaynetUp` | Whether hay has been bought for this ship, so the haynet is there (bool) |
| `Pegasus_HaynetHay` | How much hay is in the net, 0 to 1 (float; 0.6.10; missing means empty) |
| `Pegasus_FlyBackBought`, `Pegasus_FlyToDoorBought` | Ship homing and Main door homing bought (bool; 0.6.19) |
| `Pegasus_UpgSpeed`, `Pegasus_UpgStrongBack`, `Pegasus_UpgHealth` | Swift wings, Strong back and Hardy heart bought in the store (bool; 0.6.20) |

A figurine saves one integer through the game's own item save data: the pegasus's number.

#### Old saves (from 0.2.0 and before)

Old saves have jars in them. A jar saved one integer: above 0 is the pegasus inside, -1 is empty, and -2 or less is empty but home to pegasus 1, 2, 3... The game saves items by their index in its list of every item, and LethalLib lists shop items before plain items, so removing the jar from that list would shift every later item and swap them in old saves (bags, carrots, figurines, other mods' items). So `Jar` is still registered exactly as before (`Pegasus_Jar`, a shop item), then taken out of the store on every `Terminal.Start`. When an old jar loads, the host (`Jar.Migrate`, 1 s after it spawns):

1. adds the old jar price to `Terminal.groupCredits` and syncs it (`SyncGroupCreditsClientRpc`);
2. if it held a pegasus that isn't already live or a figurine, spawns a `Figurine` of it where the jar stood (same parent and in-ship / in-factory flags);
3. despawns the jar.

The old `Jar` settings and `WaitAtJar` are removed from the settings file (see [Settings](#settings)). `PegData` is unchanged, so `Pegasus_Pegasi` loads as before.

### Networking

All traffic uses Netcode `CustomMessagingManager` named messages. JSON payloads (`Msg`, serialised with Newtonsoft.Json) unless noted.

| Message | Direction | Delivery | Content |
|---|---|---|---|
| `Pegasus.Act` | client to host (the host calls its handler directly for itself) | reliable sequenced | A request: `ask`, `askjar` (a figurine's pegasus; the name is from before 0.3.0), `askhay`, `ride`, `bail`, `thrown`, `hurt`, `load`, `takeout`, `unload`, `fit`, `feed`, `hay`, `flybuy` (0.6.19), `upgbuy` (0.6.20), `off`, `whistle` |
| `Pegasus.Info` | host to clients | reliable sequenced | One pegasus's rider, `PegData`, bag contents, items dropped, dying/dead state, taming state |
| `Pegasus.Jar` | host to clients | reliable sequenced | Which pegasus a figurine is (number and its `PegData`). The name is from before 0.3.0 |
| `Pegasus.Care` | host to clients | reliable sequenced | Food and health |
| `Pegasus.Hay` | host to clients | reliable sequenced | Binary: how much hay is in the net (float), then whether the net is up (bool; a client treats a message without it, from an older host, as up) |
| `Pegasus.Fly` | host to clients | reliable sequenced | Binary (0.6.19): both homing modes (bytes), both bought flags, both prices |
| `Pegasus.Upgrades` | host to clients | reliable sequenced | Binary (0.6.20): for each of the three upgrades, bought (bool) then price (int) |
| `Pegasus.Away` | host to clients | reliable sequenced | How many pegasi from outdoors became figurines at take-off (an int), for the message |
| `Pegasus.Whistle` | host to clients | reliable sequenced | Binary: the `playerClientId` of the player who whistled, so every game plays the whistle there |
| `Pegasus.State` | mover to host, host to everyone else | **unreliable** sequenced | Binary: network id, position, velocity, yaw, in-air flag, stamina. The host only accepts it from the current rider; NaN or infinite values are dropped |

Riding does not use the game's seated flags (`inSpecialInteractAnimation`, `inVehicleAnimation`): they change how enemies treat the rider and block items and scanning. Only `disableMoveInput` is set, and the `LateUpdate` patches keep the rider in the seat on every game.

### Assets

Embedded resources (`src/Pegasus/Resources`, logical names `Pegasus.*`): `pegasus.bytes` (mesh, skeleton, animation clips), `bag.bytes`, `carrot.bytes`, `haynet.bytes`, `wings.jpg`, `saddlebag_icon.png`, `carrot_icon.png`. There is no Unity project and no asset bundle. Materials are made at run time from the game's own shaders once they're loaded. The figurine, saddlebag and carrot borrow the game's own item sounds; the figurine also borrows the pickle jar's icon. The jar model (`jar.bytes`) was removed in 0.3.0. The pipeline that makes the `.bytes` files is in `tools/` (Blender 4.4): `rig.py` joins the skeletons, `clips.py` makes the animations, `export.py` and `export_goods.py` export (`export_jar.py` made the old jar model); `make_wings.py` paints the wing texture with code.

Memory (0.6.25): the wing texture (`wings.jpg`, 1024 x 1024) is decoded with `markNonReadable`, so only the graphics card's copy is kept. The coat map (`CoatMap`, three float arrays of 512 x 512 plus the parts, about 3.4 MB) is held through a `WeakReference` (`Model.Map`): paint jobs running together share one, the garbage collector may take it once none is running, and the next paint works it out again on its worker thread (the result is the same each time, so coats don't change). Coat textures are 512 x 512, not readable, shared by every pegasus in that coat, and destroyed once more than 6 are unused.

### Integrations

- **LethalConfig** (soft). Every setting is added with a matching control (ranged numbers as sliders, bools as checkboxes, keys as enum dropdowns, text as input fields) and its description; all are marked "requires restart" except `IdleAnimations`, which is read every frame. Only `LethalConfigSupport.Register` touches LethalConfig types, behind a `Chainloader.PluginInfos` check and `NoInlining`, so the mod loads without it.
- **Coroner** (soft). Registers three causes of death: `DeathPegasusTaming` (gravity death within 15 s of leaving a wild pegasus in the air), `DeathPegasusFellOff` (the same for a tame one; since 0.3.0 that fall itself can't kill, so this is rare) and `DeathPegasusLightning` (blast, electrocution or burning within 3 s and 12 m of a strike on a pegasus). A prefix on `PlayerControllerB.KillPlayer` sets the cause on the dying player's own game. Each key is registered once at startup and the cause Coroner returns is kept and reused (0.1.3; until 0.1.2 each death registered it again, which Coroner logs as an error). The text lines ship in `BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_pegasusinajar.xml` (source: [release/coroner](release/coroner)).
- **Company R&D research (0.6.0, queue 5hs; off by default since 0.6.1, queue 5ia; `Compat/CrdResearch.cs`):** with Company R&D installed, Pegasus adds two projects through its API: `pegasus.taming` (`AddUnlock`) and `pegasus.saddlebag` (`AddItemGear`, sold as the Saddlebag item, requires taming). Both are always added and switched with `Api.TurnOff` from the settings `TamingUnlockedBy` and `SaddlebagSoldBy`, so the host's choice reaches every player through Company R&D's rule set. By default (`Free`, `Store`) both projects are off: taming is open and saddlebags are in the game's store; setting either to `CompanyRnD` turns its project on. While taming is locked the host refuses `ride` and a carrot on a wild pegasus (clients show a message first). While saddlebags come from Company R&D, `CrdWatch` calls LethalLib's `Items.RemoveShopItem` at each lobby's terminal (LethalLib re-adds removed items when a terminal wakes). No new game patches.
- **Pegasus upgrades as research (0.6.20, `Care/Upgrades.cs`):** three more projects with no level cap (0.6.21), `pegasus.flightspeed`, `pegasus.strongback` and `pegasus.health` (`AddLevels` with maxLevel 0, read with `GetLevel`, scrap tags air/floaty, soft/metal, chemical/soft; `SetSection` gear, gear, defense), on by default (`UpgradesFrom` = CompanyRnD) and turned off with `TurnOff` when it's Store. Their scrap cost is Company R&D's own: each level costs `[Balance] CostCurveBase`^(n-1) pieces, like its own passive projects by default (another mod's projects get no per-project gain or cost settings). They need no other project first, since taming's project is off by default. Without Company R&D (or if adding them fails) they're sold in the store, and the one log warning lists everything that fell back.
- **[Company R&D](https://github.com/9-7-8/company-rnd)** (soft). At the Company, Company R&D keeps items left there; this mod keeps the pegasi to match (`CompanyStay`): outdoor pegasi are not turned into figurines at take-off, are remembered with their spot, and are put back on the next visit at 100 % food (fed while you're away). With Company R&D 0.18.0+ it uses its public storage API by reflection (`AtCompany`, `KeepsItemsAtCompany`, `KeepsStorageWhenFired`, events `StorageRestored` and `StorageFired`, from Company R&D's own assembly); with an older one, a copy of its rules (the `CompanyBuilding` scene, its `Getting fired / KeepScrap` config entry, a 3.5 s wait). No Company R&D types are referenced at compile time.
- **Enemies.** Hits on the rider are detected through `DamagePlayer`, so any enemy works. The kidnapper fox (`BushWolfEnemy`) is checked by the host and pulls its target off the pegasus. Riders stay normal players to the game; while an enemy has a rider in a kill animation (`inAnimationWithEnemy`), the seat is not enforced. None of this has been tested with real enemies.

## Public API (for other mods)

Since 0.4.0, Pegasus has a code API for mods that build on it: hand-made coats, tack, names, wild pegasi and events. It's one static class, `PegasusMod.Api` (source: [src/Pegasus/Api/Api.cs](src/Pegasus/Api/Api.cs), every member has an XML comment). **Stability: best effort.** It's documented and kept working where it can be, but it may change before 1.0; `Api.Version` (now `1`) goes up whenever a change could break a caller.

**Setup.** Reference `PegasusInAJar.dll`, and add `[BepInDependency("nine78.pegasusinajar")]` (or `SoftDependency`, keeping every Pegasus call in a method marked `[MethodImpl(MethodImplOptions.NoInlining)]` behind a `Chainloader.PluginInfos.ContainsKey` check). Register coats and tack in your `Awake`. Every player needs your mod too: a player without it sees a made-up coat instead of yours, and no tack.

| Member | Who calls it | What it does |
|---|---|---|
| `AddCoat(id, Texture2D body, Color wings, float wildWeight = 0.1f)` | anyone, at startup | Adds a hand-made coat and returns its number (below 0; the same in every game for that id). The body texture uses the same layout as the mod's own 512 x 512 coats. `wildWeight`: how often wild pegasi get it, where all the made-up coats together weigh 1 (0 = never wild) |
| `CoatNumber(id)` | anyone | The number a coat id is saved as |
| `PureBlackCoat`, `PureWhiteCoat` | anyone | The numbers of the pure black and pure white coats (since 0.6.13), for `SetCoat` or `SpawnWild` |
| `CoatTemplate(int number = 1)` | anyone | A made-up coat as a texture, to paint a hand-made one over (slow: once) |
| `AddNames(params string[])` | anyone, at startup | More names for new pegasi |
| `AddTack(id, Func<GameObject> make, TackPlace place, float speed = 1, float stamina = 1, Vector3 offset = default)` | anyone, at startup | Adds a kind of tack. `make` builds what's seen, once per pegasus (and figurine) wearing it, on every game. `place`: `Back`, `Neck`, `Head`, `Chest` or `Rump`; it follows that part of the body. `speed` and `stamina` multiply top speed and flying time. `offset` is in metres on the full-size pegasus (x right, y up, z forwards) |
| `SetTack(PegasusInfo, id, bool on)` | host | Puts tack on or takes it off. Saved with the pegasus, kept as a figurine, synced to everyone |
| `All`, `RiddenBy(player)`, `LookedAt(player)`, `Of(GameObject)` | anyone | Find pegasi, as read-only `PegasusInfo` (Id, Name, Coat, Wild, Dead, Food, Health, Stamina, Saddlebags, Flying, Rider, Tack, GameObject, Position) |
| `SpawnWild(Vector3 at, int coat = 0)` | host | A new wild pegasus there |
| `Tame(PegasusInfo)`, `SetCoat(PegasusInfo, int)`, `Feed(PegasusInfo, float)`, `ChangeHealth(PegasusInfo, float)` | host | Change one. Food and health go from 0 to 1; health at 0 kills it as any harm would |
| `event WildCount: Func<SelectableLevel, int, int>` | host | Decide how many wild pegasi wait on a moon (given the number from the settings; 0 to 10) |
| `event Tamed`, `event Died`, `event RiderChanged(PegasusInfo, PlayerControllerB rider or null)` | every game | Things that happened |
| `event WildAppeared` | host | A wild one appeared on landing (not one made with `SpawnWild`) |

Host-only calls return `false` (or `null`) on other players' games. A hook that throws is logged as a warning and skipped. Saves keep coat numbers and tack ids, so taking a mod out and putting it back keeps its coats and tack; while it's out, the coat falls back to a made-up one and the tack does nothing.

```csharp
[BepInPlugin("you.pegasustack", "Pegasus Tack", "0.1.0")]
[BepInDependency("nine78.pegasusinajar")]
public class TackPlugin : BaseUnityPlugin
{
    void Awake()
    {
        PegasusMod.Api.AddTack("you.racingsaddle", MakeSaddle, PegasusMod.TackPlace.Back, speed: 1.2f);
        PegasusMod.Api.AddCoat("you.starlight", LoadMyTexture(), new Color(0.6f, 0.7f, 1f), wildWeight: 0.05f);
        PegasusMod.Api.Tamed += p => Logger.LogInfo($"{p.Name} was tamed");
    }
}
```

## Game methods it patches

**26 game methods, 34 patches.** Generated from the built Release DLL (`PegasusInAJar.dll` 0.1.2, plus rows 23 to 26 added by hand after it) with a Mono.Cecil inventory of Harmony attributes, manual `Harmony.Patch` calls and MonoMod `On.`/`IL.` hooks, and checked against the `[HarmonyPatch]` attributes in the source (0.3.0). All are Harmony attribute patches applied by one `Harmony.PatchAll` in `Plugin.Awake`. There are **no transpilers, no manual patches and no MonoMod hooks**. `PlayerControllerB` is in `GameNetcodeStuff`; the other types are in the global namespace of `Assembly-CSharp`. The Coroner prefix is applied whether or not Coroner is installed, but returns at once without it.

| # | Game method | Patch | Can skip the original? | Patch method | Why |
|---|---|---|---|---|---|
| 1 | `PlayerControllerB::DamagePlayerFromOtherClientClientRpc` | Prefix | No | `Care/HurtPatches.Before` | Marks that the damage now being applied came from another player (sets a flag) |
| 1 | `PlayerControllerB::DamagePlayerFromOtherClientClientRpc` | Finalizer | No | `Care/HurtPatches.After` | Clears that flag even if the RPC throws; passes the exception through unchanged |
| 2 | `PlayerControllerB::DamagePlayer` | Prefix | No | `Care/HurtPatches.Damage` | Records the local player's health and the pegasus they're riding before the hit |
| 2 | `PlayerControllerB::DamagePlayer` | Postfix | No | `Care/HurtPatches.Damaged` | If the rider really lost health (or died), asks the host to hurt the pegasus by the same amount; hits from other players only with `CrewCanHurtIt` |
| 3 | `Terminal::ParsePlayerSentence` | Prefix | Yes (returns bool) | `Haynet/TerminalPatches.Buy` | `HarmonyPriority.High`. If the typed text is exactly `hay` or `buy hay` (and no confirmation is pending), returns its own node and **skips the original**; otherwise runs the original |
| 3 | `Terminal::ParsePlayerSentence` | Prefix | Yes (returns bool) | `FlyUnlocks/TerminalPatches.Buy` | `HarmonyPriority.High`. The same for the two homing purchases' words: returns its own node and **skips the original** only when the typed text is one of them |
| 3 | `Terminal::ParsePlayerSentence` | Prefix | Yes (returns bool) | `Upgrades/TerminalPatches.Buy` | `HarmonyPriority.High`. The same for the three pegasus upgrades' words |
| 4 | `Terminal::TextPostProcess` | Prefix | No | `Haynet/TerminalPatches.List` | Adds the hay line after `[buyableItemsList]` on the store page |
| 4 | `Terminal::TextPostProcess` | Prefix | No | `FlyUnlocks/TerminalPatches.List` | Adds the homing lines and the upgrade lines that are for sale, after the hay line |
| 5 | `StartOfRound::playersFiredGameOver` | Prefix | No | `CompanyStay/FiredPatch.Prefix` | Host, only with a Company R&D older than 0.18.0 (newer ones raise `StorageFired`): when the crew is fired, forgets pegasi staying at the Company unless Company R&D keeps stored items, then saves |
| 6 | `PlayerControllerB::KillPlayer` | Prefix | No | `CoronerSupport/Patches.Before` | Only when Coroner is installed: sets a pegasus cause of death on the local player's game (taming throw, falling off, lightning) |
| 7 | `HUDManager::PingScan_performed` | Prefix | No | `Hud/ScanPatch.Prefix` | Remembers `playerPingingScan` before the scan input is handled |
| 7 | `HUDManager::PingScan_performed` | Postfix | No | `Hud/ScanPatch.Postfix` | If a scan really started, shows the pegasus markers for 5 s |
| 8 | `StartOfRound::Awake` | Prefix | No | `RoundPatches.Early` | Clears the live list; host loads the saved pegasi before the ship's items (and jars) load |
| 9 | `StartOfRound::Start` | Postfix | No | `RoundPatches.Begin` | Registers the named-message handlers, borrows the pickle jar's icon and sounds, builds the haynet inside the ship |
| 10 | `StartOfRound::OnShipLandedMiscEvents` | Postfix | No | `RoundPatches.Landed` | Works out the moon's limits, forgets cached hazards, host lets out the wild pegasi |
| 11 | `StartOfRound::ShipHasLeft` | Postfix | No | `RoundPatches.Left` | Host leaves behind pegasi still outdoors (or keeps them at the Company with Company R&D) |
| 12 | `RoundManager::DespawnPropsAtEndOfRound` | Prefix | No | `RoundPatches.Cleared` | Same leave-behind pass, before the game despawns what was left outside |
| 13 | `GameNetworkManager::SaveGame` | Prefix | No | `RoundPatches.Saving` | Host, in orbit only: writes the saved pegasi (`Pegasus_Pegasi`, `Pegasus_NextId`; not pruned since 0.3.0) whether the haynet is up (`Pegasus_HaynetUp`) and its hay (`Pegasus_HaynetHay`, 0.6.10) |
| 14 | `PlayerControllerB::LateUpdate` | Prefix | No | `Riding/Patches.KeepOn` | Puts every rider in their seat before the game places the camera; for the local rider, zeroes fall value and external forces |
| 14 | `PlayerControllerB::LateUpdate` | Postfix | No | `Riding/Patches.SitDown` | After the game's animation: seated pose (legs around the pegasus, hips facing forward, only chest and head follow the look) |
| 15 | `PlayerControllerB::Jump_performed` | Prefix | Yes (returns bool) | `Riding/Patches.NoJump` | **Skips the original** for the local rider (Jump climbs instead) |
| 16 | `PlayerControllerB::Crouch_performed` | Prefix | Yes (returns bool) | `Riding/Patches.NoCrouch` | **Skips the original** for the local rider (since 0.6.19 it does nothing while riding: sinking is on Sprint, read in `Riding.Read`) |
| 17 | `PlayerControllerB::Interact_performed` | Prefix | Yes (returns bool) | `Riding/Patches.Interact` | **Skips the original** when E is used to get on, get off, or jump off a wild one; otherwise runs it |
| 18 | `PlayerControllerB::SetHoverTipAndCurrentInteractTrigger` | Postfix | No | `Riding/Patches.ShowTip` | If the game shows no tip, shows the pegasus prompts (ride, jump on, saddlebag keys) |
| 19 | `PlayerControllerB::TeleportPlayer` | Prefix | No | `Riding/Patches.Teleported` | Something else moved the local rider (teleporter etc.): dismounts them |
| 20 | `StormyWeather::Update` | Prefix | No | `Storm/Patches.Before` | Remembers the metal object the storm is aiming at (the game forgets it as it strikes) |
| 20 | `StormyWeather::Update` | Postfix | No | `Storm/Patches.After` | Host: drops the target if it's non-scrap metal packed in a saddlebag |
| 21 | `StormyWeather::PlayThunderEffects` | Postfix | No | `Storm/Patches.Strike` | Host: after a real targeted strike, hurts the pegasus if the strike landed within 3.5 m of its back |
| 22 | `StormyWeather::SetStaticElectricityWarning` | Postfix | No | `Storm/Patches.Warn` | Shows a warning to the rider and anyone within 30 m when the static warning is on an item hidden in a bag |
| 23 | `StartOfRound::ShipLeave` | Postfix | No | `RoundPatches.TakingOff` | Host: the ship is starting to take off, so every tame pegasus inside it, and with `FigurinesWhenLeaving` every tame one outdoors, becomes a figurine (`Figurine.TakeOff`) |
| 24 | `PlayerControllerB::PlayerHitGroundEffects` | Prefix | No | `Throw/LandPatch.Prefix` | Local player only, and only on the first landing within 15 s of coming off a pegasus in the air: clears `takingFallDamage` so the game adds no fall damage of its own, then applies the host's roll for a wild throw (kill, or 30 to 80 damage that leaves them alive), or for any other fall the game's damage capped at 80 and at health - 1, through `DamagePlayer` |
| 25 | `StartOfRound::ResetShip` | Postfix | No | `RoundPatches.Fired` | Every game: empties the haynet (0.6.10). Host: after being fired, forgets every pegasus that isn't live outdoors (figurines went with the ship's items), unless Company R&D keeps it at the Company |
| 26 | `Terminal::Start` | Postfix | No | `Jar/NotForSale.Postfix` | Takes the legacy jar out of the store (`Items.RemoveShopItem`) each time a terminal starts, because LethalLib adds it to every new terminal |

Not patches, but game methods it calls or overrides: `GrabbableObject.Start` (overridden by `Jar` to migrate an old jar, and by `Figurine`), `GrabbableObject.LateUpdate` (overridden by `Figurine` to stand upright in the hand), `GrabbableObject.GetItemDataToSave` / `LoadItemSaveData` (overridden by `Jar` and `Figurine` to save which pegasus), `Terminal.SyncGroupCreditsClientRpc` (refunds), `HUDManager.ChangeControlTipMultiple` / `ClearControlTips` and `GrabbableObject.SetControlTipsForItem` (the riding tips).

## Building it

- Requirements: .NET SDK (the project targets netstandard2.1), Lethal Company installed (references come from `Lethal Company_Data/Managed`, publicised by `BepInEx.AssemblyPublicizer.MSBuild`), and a Thunderstore Mod Manager profile with BepInEx and LethalLib (the `Profile` property, `HomeBase-dev` by default). LethalConfig and Coroner are compile-time references for the soft integrations: set `LethalConfigDll` and `CoronerDll` (environment or `-p:`) if the default profile paths don't exist. Paths in [`Pegasus.csproj`](src/Pegasus/Pegasus.csproj) will need changing on another computer.
- `dotnet build -c Release src/Pegasus` builds what ships. Release builds exclude the `SelfTest/` folder and every `#if DEBUG` block, so they contain no test code.
- `dotnet build -c Debug src/Pegasus` builds it with the self-test, which `tools/selftest.sh` uses.
- The build never copies itself into a mod manager profile. `tools/selftest.sh` copies a Debug build into the dedicated test profile, and refuses to run while the game is open.
- `python -I tools/package_release.py` builds Release, decompiles the whole DLL with `ilspycmd` and refuses to package if any test-code pattern (`SelfTest`, `--pegasus-`, the test-only helpers) is found, checks the version matches `Plugin.cs` and the changelog, checks the coats are locked, then writes `release/PegasusInAJar-<version>.zip` (manifest, icon, README, CHANGELOG, LICENSE, CREDITS, the DLL and the Coroner strings) and scans it for private names. It never uploads anything and never overwrites an existing package. `--check <dll>` runs only the test-code check.
- `tools/check_patches.ps1` checks that every game method the mod patches still exists in the game's `Assembly-CSharp.dll`.
- The models' original downloads aren't in this repo. To rebuild the animations, get them from the links in [CREDITS.md](CREDITS.md), then use Blender 4.4 with `--background --factory-startup --disable-autoexec` (never turn on scripts in the downloaded files). `tools/coat_preview` paints coats without the game.

## Testing

**Its first human play was on 2026-12-06: two people on their own PCs, with a large modpack.** They confirmed that taming a wild pegasus (throws included) and turning one into a figurine work. They also found a bug: on Crystallum, a modded moon whose outdoors is a cave, a pegasus got stuck outside the map. The code now never lets it pick a place to go that players can't reach, never lets it pass through things to one, and puts it back if it's somewhere players can't reach for 15 seconds; that fix passed an automated test on Crystallum on 2026-12-07 (one player). Before that it had been through our automated checks in the game, on Lethal Company v81, on one Windows PC, mostly with one player (the host), plus automated two-client LAN checks. They're our own checks, not proof that it works in a real game with friends. The full set ran on the 0.1.0 code. 0.1.1 added LethalConfig and Coroner support; two of the checks and a smoke test were run for it. 0.1.2 is the same code as 0.1.1 without the test code (now only in Debug builds). 0.1.3 fixes Coroner support (each death line is registered once; before, every pegasus death made Coroner log a duplicate-key error); its release DLL was run in a smoke test with a real pegasus fall death, before and after the fix. 0.2.0 (riding it into the ship and the figurine, the haynet only once hay is bought, the riding keys always on screen, wild ones going back after a failed taming, the throw death roll, the restyled on-screen text) passed every self-test with Modpack Builder's Core essentials set installed (basics 55, leaving 39, hazards 40, Company R&D 91, features 159), and its release zip passed a two-client LAN check with them. 0.3.0 (the jar taken out, staying put, the whistle, figurines when leaving, the haynet inside the ship, starving pegasi finding food, falls that can't kill, the scan only outdoors, old-save migration) added new self-test checks (`SelfTestTame`, `SelfTestMigrate`, and new checks in the basics, features and leaving tests); its runs are in the table below.

**Help test it with two players:** [how to test](https://9-7-8.github.io/LC_Pegasus/test-logs/HOW-TO-TEST.html) gives the mods to install, who does what, and where to send the logs.

### How a test run works

1. `tools/check_patches.ps1` checks that every game method the mod changes exists.
2. `sh tools/selftest.sh` builds the mod in Debug (only Debug builds have the self-test; release builds have no test code), copies it into a test profile in the mod manager that has only this mod and LethalLib (with `rnd`, the Company R&D build too; `PEG_PROFILE=<profile>` uses another profile, such as one with the Core essentials), and starts the game through Steam with `--pegasus-selftest`. It won't start if the game is already open, or with less than 5.5 GB of memory free.
3. The mod's own test driver (`src/Pegasus/SelfTest*.cs`) hosts a LAN game on a throwaway save, lands, and does things a player would: mounts, rides and flies, whistles, loads and unloads the saddlebags, feeds it, lets it wander, and so on. It measures what happened (positions, speeds, slopes, health, items) and takes pictures.
4. It writes every check, passed or failed, to `BepInEx/Pegasus-selftest.txt` in the profile, and quits. The script prints that file.
5. `sh tools/reload_test.sh` is four launches in a row, with Company R&D: during a visit to the Company, the first one makes the game really crash, and the second loads the save and checks the pegasi. The third really quits, and the fourth checks again.

The smoke test for 0.1.1 is a separate automated run: start the game, reach the main menu, start a new save, land on Experimentation, die, let the ship take off, and be alive again in orbit (6 steps). It then reads the log for errors and exceptions.

| Test | Checks |
|---|---|
| Everything, with Company R&D: Experimentation and the Company, then another moon and back | 91 |
| The basics, without Company R&D | 55 |
| Coats, sitting, walls, saddlebags, food, hay, wild ones, health, dying, lightning and sounds | 134 |
| Staying out of hazards: made-up ones on Assurance, and real ones on March and Adamance | 40 |
| Really leaving while riding, then being fired (`PutAwayWhenLeaving` before 0.3.0; figurines and `FigurinesWhenLeaving` since 0.2.0 and 0.3.0) | 20 to 39 |
| 0.3.0: the whistle, falls that can't kill, the scan only outdoors (`SelfTestTame`), and old jars being paid back and becoming figurines (`SelfTestMigrate`) | See the table below |
| A real crash, and quitting, at the Company with Company R&D, then loading the save (four launches) | 41 |
| 0.6.13, route changed in 0.6.14: the fly back key (`SelfTestFlyBack`, part of features, or alone with `sh tools/selftest.sh plain flyback`): from about 80 m out on open ground, and from behind a hill or rock if the moon has one, it must end in the ship (`InShipNow`) within 1.5 m of the spot beside the lever, never more than 0.08 m into a wall, within 90 s; a move key takes the reins back; it won't start inside the facility or in orbit. From 0.6.17 both runs, and a walk in by hand from 5 m out on the ground, also check that the rider ducks under the top of the doorway, that their view (camera) is never inside a wall, and that they sit up again inside as far as there's room. From 0.6.18, on open ground, a bar across its way 3.0 m up: it walks on under it with the rider ducking and their view never inside it; a bar 2.2 m up: it can't squeeze under; neither time is it inside anything. Also photographs the pure black and pure white coats (`20-coat--2100000001`, `20-coat--2100000002`) | 7 to 8, 11 more from 0.6.17, 6 more from 0.6.18; not run yet |

Some of what was measured:

- **Sitting:** whichever way the rider looked, even straight behind, their hips faced exactly the same way as the pegasus, and their camera wasn't changed. Before, looking back turned the whole rider backwards.
- **Saddlebags:** it really picked up items, and loaded and unloaded the bags. Scrap was counted once. Company R&D kept an item from the bags of a pegasus left at the Company.
- **Throwing:** it threw its rider from 35.9 m, and the game's own fall damage makes that deadly. Dying was turned off for the test.
- **Lightning:** the game's own lightning hit the pegasus in the open. Under a roof, it hit the roof instead.
- **Hazards:** in 210 seconds of wandering, it was never in a hazard or over nothing. Without the new checks, many of the places on the ground it could have chosen were in hazards (143 of 297 near water on March).
- **Getting off on steep ground:** a player put straight on a steep slope slid 6.7 m or more in 1.5 seconds. Getting off there put them on gentler ground, and they didn't slide.

### Automated two-client LAN checks

[test-logs/](test-logs): two copies of the game on one PC, connected over LAN and driven by a test plugin that lives only in test profiles. The host lands, brings a piece of scrap to the ship and takes off; the client joins, dies on the moon and is alive again in orbit. Each folder has a `summary.md` and both sides' logs. They catch basic multiplayer errors; **they are not human play, and don't count as a multiplayer test.**

- [2026-12-02-automated-2client-lan](test-logs/2026-12-02-automated-2client-lan): Pegasus in a Jar 0.1.1. Result: PASS (one `NullReferenceException` on each side, at the main menu).
- [2026-12-02-automated-2client-lan-combined-pack](test-logs/2026-12-02-automated-2client-lan-combined-pack): all our mods and forks together, with Pegasus in a Jar 0.1.1. Result: PROBLEMS; the client never joined, so the run didn't complete.
- [2026-12-05-lan-2client](test-logs/2026-12-05-lan-2client): the code that became 0.2.0. Result: PASS, 0 differences; the joining client asked the host whether the haynet is up.
- [2026-12-06-lan-core-essentials](test-logs/2026-12-06-lan-core-essentials): the 0.2.0 release zip with the Core essentials and Blame Finder. Result: PASS, 0 differences, no errors from this mod.
- [2026-12-07-lan-core-essentials](test-logs/2026-12-07-lan-core-essentials): the 0.3.0 release zip with the Core essentials, Modpack Harmonizer 0.1.18 and Blame Finder. Result: PASS, 0 differences, no errors from this mod (the client's one IOException is the game's own: two copies on one PC share a settings file).

### Not tested

- playing with other people
- how riding feels, and how the sounds sound (only one short human session so far)
- monsters attacking or grabbing riders
- most other moons, modded moons, and real flooding
- mods that replace player models
- being fired with pegasi at the Company, or quitting or crashing anywhere else
- loading a real save from 0.2.0 or older (the migration is tested with jars the self-test makes)
- the whistle, staying put and figurines when leaving with two players
- the haynet with mods that change the ship, and unusual items in the bags
- big modpacks
- the Coroner death lines for being thrown off while taming and for lightning (falling off a tame one was tested with a helper that sets up the fall; the wild throw and lightning use the same code but haven't happened with Coroner installed)
- the LethalConfig menu itself, opened and changed by hand
- the idle moves (0.6.3): built and checked in code only; not yet seen in the game, and the numbers are a first guess

### Every test run

Copied from [TESTING.md](TESTING.md), which also has a summary by version. Every run was with one player, the host, except where a row says otherwise. Launches that never started (not enough memory) aren't listed. The crash and quit test is four launches; where the records give them together, they're one row.

<details>
<summary>Every test run (78)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-11-29 | First version (before 0.1.0) | v81 | 1 | None (LethalLib only) | Self-test: jar, riding, wandering | 41/45: new items count as indoors, grazing lowered its head, it hovered instead of walking; fixed |
| 2026-11-29 | First version | v81 | 1 | None | Self-test | 46/46 |
| 2026-11-29 | First version | v81 | 1 | None | Self-test, with higher wings and the seat further back | 47/47 |
| 2026-11-29 | First version | v81 | 1 | Company R&D | Self-test, then the Company: a pegasus left there while the ship went to another moon | 77/77 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Self-test with putting away and saving | 82/84: the rider landed 5.1 m away after getting off, and it never walked in 110 s; fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Self-test | 84/84, but the rider still moved 1.9 m after getting off; looked into |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Self-test, logging the rider after getting off | 53/53 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Not recorded | Getting off beside a steep slope | 55/56: the slope was too short to make the player slide; test changed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Not recorded | Getting off beside a steep slope at least 2.5 m long | 56/56: a player slid 7.21 m on 56 degrees; getting off there put them on 35 degrees, and they didn't slide |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Self-test with every fix | 87/87 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Crash and quit test, first launch | 8/9: the test put the jar's resting place in the ship, and stopped before the crash; test fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Crash and quit test, first launch | Failed before the crash: the pegasus outdoors had wandered off and didn't go into its jar; test fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Crash and quit test, first launch | 10/10, but it stopped before the crash; test fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Crash and quit test, all four launches | All passed: pegasi came back after a real crash and after quitting |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Really leaving with `PutAwayWhenLeaving` on while riding, then being fired | 20/20 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Features: coats, sitting, whole-body collision | 26/26 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Features, with everything new | 95/98: all 3 failures were in the test; a throw couldn't kill, so throws go higher now |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Features | 104/108: lightning hurt it when the strike hit a rock above, and throws measured height wrongly; both fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Features, with a roof test | 109/110: the roof check was under a rock, so it proved nothing; test fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Features | 111/111 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Everything with Company R&D, with saddlebags, food and hay | 90/92: both failures were in the test; fixed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Everything with Company R&D | 91/91 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | Leaving and being fired | 20/20 |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | Company R&D | Crash and quit test, all four launches (three used an in-between build) | All passed |
| 2026-11-29 | Before 0.1.0 | v81 | 1 | None | The basics | 55/55 |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | None | Hazards: made-up ones on Assurance, real ones on March and Adamance | 40/40 |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | None | Features | 111/111 |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | Company R&D | Everything with Company R&D | 91/91 |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | None | Leaving and being fired | 20/20 |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | Company R&D | Crash and quit test, all four launches | 10 + 10 + 11 + 10, all passed |
| 2026-11-29 | 0.1.0 code, before the rider fix | v81 | 1 | None | The basics | 55/55 |
| 2026-11-29 | 0.1.0 | v81 | 1 | None | Features, with new checks that riders face forward | 134/134 |
| 2026-12-01 | 0.1.1 | v81 | 1 | None | Features | 134/134 |
| 2026-12-01 | 0.1.1 | v81 | 1 | None | The basics | 55/55 |
| 2026-12-01 | 0.1.1 | v81 | 1 | LethalConfig, Coroner, Company R&D 0.5.4, Crew Expendable 0.1.2, Collider Fix 0.1.1, Firing & Team Wipe Patcher 0.1.1 | Smoke test: menu, new save, land on Experimentation, die, take off, back in orbit; LethalConfig and Coroner | 6/6 steps, 0 errors, 0 exceptions; 38 settings registered with LethalConfig; Coroner loaded the death lines |
| 2026-12-04 | 0.1.2 (before the fix) | v81 | 1 | Coroner 2.4.2, MoreCompany 1.14.0, VoodooEnemy 2.1.0, VileVendingMachine 1.1.2, Blame Finder 0.1.1 | Smoke test (menu, new save, land on Experimentation, die, take off, back in orbit) with a test-only helper, `tools/coroner_probe`, that turns the smoke test's death into a fall just after coming off a pegasus in the air, so the mod's own Coroner code runs as in play | 6/6 steps, but **1 error**: Coroner's "Tried to register duplicate Cause of Death key (DeathPegasusFellOff)!" at the death. The report line itself was right (`DeathPegasusFellOff`, "Fell off a pegasus and fell to their death.") |
| 2026-12-04 | 0.1.3 | v81 | 1 | Coroner 2.4.2, MoreCompany 1.14.0, VoodooEnemy 2.1.0, VileVendingMachine 1.1.2, Blame Finder 0.1.1, VoodooEnemy v81 Patch | Same | 6/6 steps, **0 errors**, 0 exceptions. Coroner recorded `DeathPegasusFellOff` ("Took the scenic route down."); no duplicate-key error |
| 2026-12-04 | Unreleased (after 0.1.3) | v81 | 1 | None | Features self-test with new checks: the haynet hidden until hay is bought, the riding keys in the game's control tips the whole ride, a wild one going back to where the ride began after a jump-off and after a 31 m throw, and two jars and a shovel dropped at one point the way the drop ship does | 146/146. Tips read "Take off / rise : [Space] \| Sink / land : [Control] \| Get off : [E]"; it was back 6.6 s after the throw; each jar moved about 0.56 m off the shovel |
| 2026-12-04 | Unreleased (after 0.1.3) | v81 | 2 (two copies on one PC, LAN, automated) | None (Blame Finder rode along) | Two-client LAN smoke test | **Stopped early:** the run was ended when the PC ran low on memory, while the ship was landing. Before that: the client joined, and its log says "The host says the haynet is not up yet" (a joining player asks the host whether the net is up). Only the game's own start-up error |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving: a pegasus staying put in the ship, becoming a figurine at take-off and waking after landing (`test-logs/2026-12-05-ship-figurine-throw-ui/`) | 33/33 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Features, with the new riding panel, the restyled on-screen text and the throw death roll | 159/159 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving, with the carryable figurine and the haynet kept after being fired (`test-logs/2026-12-05-haynet-fired-figurine-carry/`) | 35/36: a second figurine didn't count as lying on the floor; fixed |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving, again | 21/22: a figurine made at take-off has no parent once spawned, so it didn't count as on the floor; fixed |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving: carrying the figurine, waking it from the cupboard, the haynet kept after being fired | 38/38 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | The basics | 54/55: the test still expected `PutAwayWhenLeaving` off by default; test fixed |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Hazards | 40/40 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | Company R&D | Everything with Company R&D | 91/91 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 2 (two copies on one PC, LAN, automated) | None (Blame Finder rode along) | Two-client LAN smoke test (`test-logs/2026-12-05-lan-2client/`) | Pass, 0 host/client differences; the client asked the host about the haynet ("not up yet"); only the game's own errors |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving | 14/18: the ridden pegasus was left behind and the far one put away, because distances were measured from the ship already in the sky; fixed |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving | 39/39 |
| 2026-12-05 | Unreleased (after 0.1.3) | v81 | 1 | None | Leaving, logging the put-away order | 39/39 (21 m, 21 m and 80 m from where the ship stood) |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Core essentials (MoreCompany, LethalLib, ReservedItemSlotCore, ReservedFlashlightSlot, InputUtils, LethalLevelLoader, Lategame Upgrades, HookGenPatcher, LethalConfig, FixPluginTypesSerialization, Coroner, MonoDetour, CSync, Interactive Terminal API, Modpack Harmonizer 0.1.11), Blame Finder 0.1.1 | The basics (`test-logs/2026-12-06-core-essentials/`) | 55/55 |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Same | Leaving: figurine, carrying it, the cupboard, the haynet kept after being fired, putting away | 39/39 |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Same | Hazards | 40/40 |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Same, plus Company R&D 0.6.0 | Everything with Company R&D | 88/91: the test's fault. Company R&D's own file for the test save still held 3 items left "at the Company" by the previous day's run, and put them back; the test now deletes that file with its save |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Same, plus Company R&D 0.6.0 | Everything with Company R&D, test fixed | 91/91 |
| 2026-12-06 | 0.2.0 code | v81 | 1 | Core essentials, Blame Finder 0.1.1 | Features | 158/159: the saddlebag tip read "[Digit3]", because Modpack Harmonizer moves the bag key from B to 3 and the tip wrote the key's code name; fixed (keys as the keyboard names them) |
| 2026-12-06 | 0.2.0 | v81 | 1 | Same | Features, with the key-name fix | 159/159, including "before any hay is bought, the haynet isn't there" |
| 2026-12-06 | 0.2.0 (release zip) | v81 | 2 (two copies on one PC, LAN, automated) | Core essentials, Blame Finder 0.1.1 | Two-client LAN smoke test: host lands, brings scrap to the ship, takes off; client joins, dies, is alive again in orbit (`test-logs/2026-12-06-lan-core-essentials/`) | Pass, 0 host/client differences, nothing froze. The client asked the host about the haynet ("not up yet"). Errors, none from this mod: LethalLevelLoader's transpiler at startup, the game's `IngamePlayerSettings` and `RagdollGrabbableObject` errors, and a missing-file error in the game's `HUDManager.SetSavedValues` on the host (the two copies share one save folder) |
| 2026-12-06 | 0.2.0 (GitHub pre-release) | v81 | 2 (two people, each on their own PC) | A large friends' modpack with Blame Finder, including the Crystallum moon | First human two-player play: taming a wild pegasus (two throws, then it went back to where the ride began) and riding one into the ship to turn it into a figurine | The players confirmed the taming cycle and the figurine work. Found: on Crystallum, a cave moon, a pegasus got stuck outside the map (the pegasus could pick places to wander to past the cave's walls and pass through them); fixed after 0.2.0, not tested yet |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Blame Finder | Everything with Company R&D | 85/86: a pegasus got off at the Company counted as outside the map (the Company has hardly any navmesh), so its spot moved 16 m; fixed (`Area.NavChecks`) |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Blame Finder | Everything with Company R&D, again | 85/87: back at the Company, the one left there was judged by the last moon's limits before the ship had landed and moved; fixed (the limits are forgotten when the ship leaves) |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Blame Finder | Everything with Company R&D, again | 87/87 |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | After a real crash and after quitting at the Company (four launches) | 11, 9, 12 and 9: all passed |
| 2026-12-07 | 0.3.0 code | v81 | 1 | A copy of a large friends' modpack (253 plugins) and a copy of a real save made with 0.2.0 | Loading the old save | 5/6: three old jars paid back and three figurines, but the game logged "Scan node is missing" for each old jar; fixed (the hidden jar has a scan node nothing can find) |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | Loading the old save, again | 6/6: 360 credits paid back for 3 jars, all 3 pegasi are figurines in the ship, no errors |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Core essentials, Blame Finder 0.2.0, Crystallum | Crystallum (the cave moon where a pegasus got stuck): getting off, where it wanders, one put past the cave walls, a wild one wandering for 2 minutes | 13/13 (the one past the walls was back in 34 s) |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | The basics | 55/55 |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | Features (whistle, haynet in the ship, starving, falls) | 169/169 |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | Hazards | 39/40: a wild pegasus wandering on Assurance spent 4 s inside the test's made-up deadly area |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | Hazards, again | 40/40 (0 s in a hazard). The 4 s above weren't seen again; not explained yet |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same | Leaving: figurines when leaving, being fired | 36/36 |
| 2026-12-07 | 0.3.0 code | v81 | 1 | Same, plus Company R&D | Everything with Company R&D | 87/87 |
| 2026-12-07 | 0.3.0 (release zip) | v81 | 2 (two copies on one PC, LAN, automated) | Core essentials, Modpack Harmonizer 0.1.18, Blame Finder 0.2.0 | Two-client LAN smoke test (`test-logs/2026-12-07-lan-core-essentials/`) | PASS, 0 differences, no errors from this mod |
| 2026-12-07 | 0.3.1 code | v81 | 2 (two copies on one PC, LAN, automated) | Core essentials, Modpack Harmonizer 0.1.20, Blame Finder, Company R&D 0.6.2 | `--pegasus-mp-items` (5gj) with parent syncing left on as in 0.3.0 (`--pegasus-keep-parent-sync`): the client carries a saddlebag and a carrot into the ship; a tame pegasus in the ship and one outdoors become figurines at take-off; the client picks each figurine up in orbit and drops it (test-logs/2026-12-07-5gj-items-lan/peg-before; run 1 had a test fault: a figurine laid on a moon wakes up as a pegasus) | Client: 8 "Only the server can reparent NetworkObjects" errors, and both take-off figurines weren't attached to the ship on the client; host 0 |
| 2026-12-07 | 0.3.1 code | v81 | 2 (two copies on one PC, LAN, automated) | Same | `--pegasus-mp-items` with the fix (peg-after) | Host 7/7, client 16/16, 0 reparent errors; both take-off figurines on the ship for the client too |
| 2026-12-07 | 0.3.1 code | v81 | 1 | Core essentials, Blame Finder | Leaving: figurines when leaving, being fired (test-logs/2026-12-07-0.3.1-core/depart) | 36/36 |
| 2026-12-07 | 0.3.1 code | v81 | 1 | Same | The basics (test-logs/2026-12-07-0.3.1-core/plain) | 55/55 |
| 2026-12-08 | 0.4.0 code | v81 | 1 | Core essentials, Blame Finder | Features with the new API checks (hand-made coat, a coat whose mod is missing, tack at all five places, speed and stamina, names, the WildCount hook, SpawnWild, Tame, Feed, ChangeHealth and the events; pictures of the tack) (test-logs/2026-12-09-0.4.0-core/features) | 191/191 (the first run put the neck tack on the throat; fixed, then 191/191) |
| 2026-12-08 | 0.4.0 code | v81 | 1 | Same | The basics (test-logs/2026-12-09-0.4.0-core/plain) | 55/55 |
| 2026-12-08 | 0.4.0 code | v81 | 1 | Same | Leaving: figurines when leaving, being fired (test-logs/2026-12-09-0.4.0-core/depart) | 36/36 |
| 2026-12-08 | 0.4.0 (release zip) | v81 | 2 (two copies on one PC, LAN, automated) | Core essentials, Modpack Harmonizer 0.1.24, Blame Finder 0.2.2 | Two-client LAN smoke test on Experimentation, one wild pegasus waiting (test-logs/2026-12-09-0.4.0-lan) | PASS, 0 differences, 0 reparent errors, no errors from this mod |
| 2026-12-09 | 0.5.0 code | v81 | 1 | Core essentials, Blame Finder | Features with the new haynet-call checks (off: none comes; it comes from 71 m and eats, a quarter of the net gone; one more taming try; still wild, new spot just outside the ship; walks back and waits; not called again) (test-logs/2026-12-09-0.5.0-features) | 197/197 |
| 2026-12-09 | 0.5.0 code | v81 | 1 | Same | The basics (test-logs/2026-12-09-0.5.0-plain) | 55/55 |
| 2026-12-09 | 0.5.0 (release zip) | v81 | 2 (two copies on one PC, LAN, automated) | Core essentials, Blame Finder | Two-client LAN smoke test on Experimentation, one wild pegasus (test-logs/2026-12-09-0.5.0-lan) | PASS, 0 differences, no errors from this mod |
| 2026-12-09 | 0.6.0 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder, Company R&D 0.15.0 | With Company R&D (`rnd`; test-logs/selftest-060-rnd.txt) | 95/95, with the new research checks: both projects on, taming locked until researched, a wild pegasus can't be ridden while locked, saddlebags off the game's BUY and store page, carrots still sold |
| 2026-12-09 | 0.6.0 code | v81 | 1 | Same, without Company R&D | The basics (test-logs/selftest-060-plain.txt) | 55/55 |
| 2026-12-10 | 0.6.1 code | v81 | 1 | Core essentials (incl. Reserved Item Slots), Blame Finder, Company R&D 0.17.0 | With Company R&D (`rnd`; test-logs/selftest-061-rnd.txt) | 97/99: the test's fault (its new waits let the pegasus wander off before the riding check); after the test fix 99/99, with the new default checks: both projects off, taming open, saddlebags in the game's store; then both switched on: the 0.6.0 research checks |
| 2026-12-10 | 0.6.1 code | v81 | 1 | Same, without Company R&D | The basics (test-logs/selftest-061-plain.txt) | 55/55 |
| 2026-12-12 | 0.6.2 code | v81 | 1 | Core essentials, Blame Finder, Company R&D 0.18.1 | With Company R&D: pegasi left at the Company put back on its StorageRestored event | 99/99 (after a test fix: a fed pegasus heals a little while it waits, so the health check allows +0.04) |

</details>

## Known limits and compatibility

- Its wings can go through walls. The rest of its body can't, unless it's stuck on the way back to its spot with no rider, or its spot is right next to a wall. Its tail can too.
- It can't go inside the facility. A figurine can be carried in, but only wakes on the ship's floor or outdoors.
- With `FigurinesWhenLeaving` off, leaving one outdoors anywhere but the Company (with Company R&D) loses it for good.
- The whistle is read with the Input System's `Keyboard.current`, not InputUtils, so it can't be rebound in the game's controls menu (use `WhistleKey`) and doesn't work on a gamepad.
- Saving happens only in orbit (by design, matching the game). A crash or quit during a visit rolls pegasi back to the last orbit save.
- Settings are not synced; give every player the same config.
- Bodies don't fit in saddlebags. Unusual modded items in bags haven't been tested.
- The haynet is placed at a fixed point inside the vanilla ship (`Haynet.At`, by the file cabinet, measured in the game); mods that change the ship's inside or move its furniture may put it in the wrong place (untested).
- Mods that replace player models: the seated pose needs the vanilla thigh, shin and foot bones; a model without them isn't posed (untested).
- `Terminal.ParsePlayerSentence` is patched at high priority and returns its own node only for exactly `hay` or `buy hay` (and not while the terminal is waiting for another confirmation); everything else falls through to the game and other terminal mods.
- The rider's `Jump_performed`, `Crouch_performed` and `Interact_performed` are skipped while riding; other mods that hook those inputs won't see them then.

## Licence and credits

The code is GPL-3.0, see [LICENSE](LICENSE). The horse model isn't, and the saddlebag is CC0; see [CREDITS.md](CREDITS.md):

- "Pegasus" by Erina eka syaharani, CC BY 4.0, changed (skeletons joined, at most 4 bones per vertex, new body texture layout, new animations).
- "Bag" by Quaternius, CC0.
- Coat colours adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- Carrot, haynet, wing texture and sounds are made with code for this mod.

Nothing from the game is included. This is an unofficial fan mod, not connected to the game's developer.
