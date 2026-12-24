# Pegasus

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-4a7fb5?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-4a7fb5?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-4a7fb5?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-4a7fb5?style=flat-square&labelColor=1d1f24)
[![code licence: GPL-3.0](https://img.shields.io/badge/code%20licence-GPL--3.0-4a7fb5?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_Pegasus/blob/HEAD/LICENSE)

**Tame a wild pegasus, ride it across the moon, and fly your scrap back to the ship.**

Walking loot from the main entrance back to the ship, one trip after another, is the slowest and most tedious part of Lethal Company. Pegasus turns it into a side quest: find a wild pegasus on the moon, win it over with a carrot (or jump on and hope it doesn't throw you off a cliff), then ride it across the map, soar over the terrain and carry a whole haul home in its saddlebags. Made for Lethal Company v81.

*Formerly **Pegasus in a Jar**. Since 0.3.0 there's no jar: your pegasus stays where you leave it, comes when you whistle, and rides home with you as a figurine. Your saves and settings carry over, and old jars are paid back.*

![A player gliding on a pegasus with its wings spread, high above Experimentation](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/gliding-in-game.jpg)

*All the screenshots on this page were taken in the game by automatic tests, and all except this one used an extra light. The credits are at the bottom.*

## Why install it

- **Faster scrap runs.** It moves as fast as a running player, on the ground or in the air, and heavy loads slow it only a quarter as much as they'd slow you.
- **Carry more than four items.** Up to 8 saddlebags, one item each, two-handed scrap included. One key unloads the lot into the ship.
- **Fly over the awkward parts of a moon.** Cliffs, long detours and ship landings far from the main entrance matter less when you can take off and glide.
- **A mount that behaves.** Get off and it stays right there. Press **K** to whistle, and it trots or flies over to you. No more hunting for your horse.
- **Never leave it behind by accident.** When the ship takes off, every tame pegasus shrinks into a little figurine on the ship's floor and wakes up once you land. Its saddlebags are unloaded into the ship for you (into the ship inventory, with ShipInventoryUpdated and its chute).
- **A new reason to visit dangerous moons.** Wild pegasi are likelier on riskier moons, so taming one is a reward for going somewhere scary.
- **A slightly silly side quest for the whole crew.** A failed taming flings the rider high into the air. The landing always hurts, and one throw in ten is deadly. Great for everyone watching. Falling off a tame one can't kill you.
- **Something to look after.** It gets hungry and it can be hurt. A starving one goes off to find food by itself, so it's a small, satisfying chore instead of a chore that ruins your run.

## Problems this solves

If any of these sound like your runs, this mod is for you:

- "Carrying scrap back to the ship takes forever" or "the ship is so far from the main entrance"
- "My inventory is full" and "I can only carry four items"
- "Two-handed scrap takes up my hands and slows me down"
- "Heavy scrap makes me too slow to outrun monsters"
- "I forgot my pet on the moon", "my mount wandered off before we left" or "where did my horse go?"
- "Falling off my mount killed me"
- Looking for a **Lethal Company mount mod**, a **rideable horse**, a **flying mount**, a **pet you can ride and call with a whistle**, or a **scrap transport mod** that fits the game's feel

## How it works

1. **Buy a carrot** (30 credits) at the terminal.
2. **Find a wild pegasus.** Every moon has some waiting (1 to 3), and riskier moons have more. **Feed it the carrot** to tame it. Or jump on and hope: it might climb up and throw you off. **The landing always hurts, and 10% of throws kill you** (the host can change the chance).
3. **Ride it outdoors (E).** It walks and flies with momentum like a real horse. Hold Jump to rise, and Sprint (Shift) to sink. Flying uses stamina. When that runs out, it glides down safely.
4. **Get off, and it stays put.** It waits right where you left it (on the ground below, if you got off in the air), head up, looking around, flicking its ears and tail, and now and then grazing or settling its wings. **Press K to whistle** outdoors or in the ship, and every tame pegasus within 150 m comes to you.
5. **Let it fly you.** Get **Ship homing** and **Main door homing**: with Company R&D, research them (paid in scrap); without it, buy them at the terminal ($200 each, in the Pegasus section with hay and saddlebags). Then, riding outdoors, press **H** to fly back into the ship, or **J** to fly to the facility's main entrance. Any move key takes the reins back. The host can make them free or turn them off instead.
6. **Make it better.** Three upgrades for every pegasus on the ship: **Swift wings** (flies 25% faster), **Strong back** (eats a third less, and weight slows it half as much) and **Hardy heart** (50% more health). With Company R&D, each is a research project paid in scrap, with no level cap. Without it, type `swift wings`, `strong back` or `hardy heart` at the terminal ($300, $250, $350).
7. **Give it saddlebags** (60 credits each, up to 8). Each one holds an item of any size, except bodies. Press **B** to put an item in or take one out, and **U** by the ship to put everything in the ship. With [ShipInventoryUpdated](https://thunderstore.io/c/lethal-company/p/LethalCompanyModding/ShipInventoryUpdated/) and its chute on the ship, U puts it straight into the ship inventory.
8. **Keep it fed.** Riding makes it hungry, and heavy loads make it hungrier. It slowly grazes outdoors when nobody is riding it. For a quick meal, land and type `hay` at the terminal (50 credits) to fill the haynet inside the ship, by the file cabinet. A starving pegasus walks to the hay, or out to the grass, by itself. Hay in the net also calls the wild pegasi on the moon: each one comes once for a meal, which makes it easier to tame, and then waits just outside the ship.
9. **Just leave.** As the ship takes off, every tame pegasus becomes a little figurine on the ship's floor, and it's itself again once you land. The host can turn that off, and then any left outdoors are gone for good.

## Screenshots

**Riding one:**

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/riding-in-game.jpg)

**All 8 saddlebags, loaded up:**

![A player on a pegasus wearing eight saddlebags](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/saddlebags-in-game.jpg)

**Whistle, and it comes:**

![A pegasus with saddlebags flying towards the player after a whistle](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/whistle-coming-in-game.jpg)

![The pegasus standing beside the player who whistled](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/whistle-came-in-game.jpg)

**Your pegasi ride home as figurines:**

![Two pegasus figurines on the ship floor after take-off](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/figurines-in-game.jpg)

**The haynet inside the ship:**

![The haynet inside the ship, filled with hay, by the file cabinet](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/haynet-ship-in-game.jpg)

**A carrot,** for taming wild ones:

![A carrot standing on its tip](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/carrot-in-game.jpg)

## Every pegasus is one of a kind

<details>
<summary>Spoiler: every coat in one picture (part of the fun is finding them yourself)</summary>

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/coats.jpg)

*Rendered in Blender, not taken in the game. The wings are shrunk, so you can see the coats.*

</details>

- **Its own name and coat:** bay, dapple grey, spotted, pinto, magical, rare pure black and pure white, and many more. The coats are painted with code adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- **Easy to find again.** A tame one stays where you got off, and comes when you whistle. By itself, it stays out of water and quicksand, away from deadly places, and off the edge of the map. Scanning outdoors or in the ship shows where your tame ones are, anywhere on the map.
- **Real danger.** Monsters go after the rider, not the pegasus, but hits on the rider hurt it too. It can die for good, but it lands you safely first, and everything it was carrying drops there.
- **Watch the weather:** in a storm, lightning can strike it if you or its bags have metal scrap.

## Settings and other mods

- **Nearly everything has a setting:** speed, flying time, prices, hunger, how often wild ones appear on each moon, how far your whistle carries, whether pegasi come along as figurines, your own whistle and bag keys, and whether you see its idle moves.
- **[LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/):** every setting is in its in-game menu, with sliders and dropdowns.
- **[Coroner](https://thunderstore.io/c/lethal-company/p/EliteMasterEric/Coroner/):** deaths a pegasus causes (thrown off while taming, falling off, lightning) get their own lines on the performance report.
- **[Store Sections](https://github.com/9-7-8/LC_StoreSections):** the saddlebag, carrots, hay, the homing and the upgrades get their own PEGASUS section in the store.
- **[Company R&D](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/):** a pegasus you leave at the Company is still there when you come back, and has been fed. The three upgrades, Ship homing and Main door homing are research projects paid in scrap (settings turn that off). If you like, taming and saddlebags can become research too (two settings; off by default).
- **Make your own add-ons:** Pegasus has a public API for other mods: new coats (wild ones can wear them too), saddles and other tack, names, and events. See the [GitHub page](https://github.com/9-7-8/LC_Pegasus#public-api-for-other-mods).

## Good to know

- **Everyone needs the mod, and the same version.** Settings aren't shared between players, so it's best if they match.
- **It has had one session with two people so far** (see Testing below). Pegasi belong to the whole crew, and the [wiki](https://github.com/9-7-8/LC_Pegasus/blob/main/wiki/Playing-Together.md) explains how it's meant to work with friends.
- **Its wings and tail can go through walls.** The rest of its body can't, unless it's stuck on the way back to its spot with no rider, or its spot is right next to a wall.
- **Coming from Pegasus in a Jar?** Your saves and settings carry over. Each old jar is paid back, and a full one becomes a figurine of its pegasus. [The wiki](https://github.com/9-7-8/LC_Pegasus/blob/main/wiki/Old-Jars.md) has the details.
- **Stuck? [The wiki](https://github.com/9-7-8/LC_Pegasus/blob/main/wiki/Home.md) explains everything (spoilers!),** including [problems and fixes](https://github.com/9-7-8/LC_Pegasus/blob/main/wiki/Problems-and-Fixes.md).

**If something breaks,** please [report it on GitHub](https://github.com/9-7-8/LC_Pegasus/issues) and include your `LogOutput.log`. Check it for anything private first.

## Making a video?

**We'd love to see our mods in YouTube videos!** If you use one, please [open an issue on GitHub](https://github.com/9-7-8/LC_Pegasus/issues/new) and leave us a comment with the link, so we can watch it.

## Credits and licence

The code is GPL-3.0, and it's [on GitHub](https://github.com/9-7-8/LC_Pegasus). The models have their own licences:

- [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed
- [Bag](https://poly.pizza/m/Wq1JPPqHZS) by Quaternius, CC0, changed
- Coat colours adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats) by 9-7-8, used with permission

CREDITS.md, inside the download, says what was changed. This is an unofficial fan mod, not connected to the game's developer.

## Testing

**On 2026-12-06 two people played it together for the first time,** with a large modpack: taming a wild pegasus and turning one into a figurine both worked. They also found a pegasus stuck outside the map on Crystallum, a cave moon; that's fixed in 0.3.0, and an automated run on Crystallum passed. Before that it had been through our own automated checks in the game, on Lethal Company v81, with one player (the host): the jar (before 0.3.0), riding and flying, the saddlebags, food and hay, wild pegasi, hazards, lightning, saving after a crash or quitting, and Company R&D. 0.1.3 fixes an error Coroner logged on every pegasus death; we checked it with a real fall from a pegasus, with Coroner installed: the right line on the report, and no error. **0.2.0** passed every one of those checks again with the mods most players run (MoreCompany, LethalConfig, Coroner, Lategame Upgrades, LethalLevelLoader, the reserved slots and their libraries), including the haynet staying away until you buy hay.

On 2026-12-02, 2026-12-05, 2026-12-06 (0.2.0) and 2026-12-07 (0.3.0 and 0.3.1) and 2026-12-08 (0.4.0) we also ran an automated two-client check over LAN (two copies of the game on one PC, driven by a test program, not people): the second player joined, died and came back in orbit, and both games saw the same pegasus. That catches basic multiplayer errors, but it isn't a multiplayer test. The logs are [on GitHub](https://github.com/9-7-8/LC_Pegasus/tree/main/test-logs).

Not tested yet: the idle moves from 0.6.3 (checked in code only so far), how riding feels and sounds, monsters attacking riders, most other moons and modded moons, mods that replace player models, and big modpacks. Details are in [TESTING.md](https://github.com/9-7-8/LC_Pegasus/blob/main/TESTING.md).

<details><summary>Every test run (78)</summary>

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
| 2026-12-09 | 0.6.0 code | v81 | 1 | Core essentials, Blame Finder, Company R&D 0.15.0 | With Company R&D: taming and saddlebags as research | 95/95 |
| 2026-12-09 | 0.6.0 code | v81 | 1 | Same, without Company R&D | The basics | 55/55 |
| 2026-12-10 | 0.6.1 code | v81 | 1 | Core essentials, Blame Finder, Company R&D 0.17.0 | With Company R&D: free by default, research when switched on | 99/99 (after a test fix) |
| 2026-12-10 | 0.6.1 code | v81 | 1 | Same, without Company R&D | The basics | 55/55 |
| 2026-12-12 | 0.6.2 code | v81 | 1 | Core essentials, Blame Finder, Company R&D 0.18.1 | With Company R&D: pegasi left at the Company put back on its StorageRestored event | 99/99 (after a test fix: a fed pegasus heals a little while it waits, so the health check allows +0.04) |

</details>
