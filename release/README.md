# Pegasus in a Jar

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-4a7fb5?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-4a7fb5?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-4a7fb5?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-4a7fb5?style=flat-square&labelColor=1d1f24)
[![code licence: GPL-3.0](https://img.shields.io/badge/code%20licence-GPL--3.0-4a7fb5?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/LC_PegasusInAJar/blob/HEAD/LICENSE)

**Tame a wild pegasus, keep it in a jar, and fly your scrap back to the ship.**

![A player gliding on a pegasus with its wings spread, high above Experimentation](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/gliding-in-game.jpg)

*All the screenshots on this page were taken in the game by automatic tests, and all except this one used an extra light. The credits are at the bottom.*

**Stuck? [The wiki](https://github.com/9-7-8/LC_PegasusInAJar/blob/main/wiki/Home.md) explains everything (spoilers!).**

## How it works

1. **Buy a Pegasus jar** (120 credits) and a **carrot** (30 credits) at the terminal. New jars are empty.
2. **Find a wild pegasus.** Any outdoor moon might have one, and riskier moons are likelier to. **Feed it the carrot** to tame it. Or jump on and hope: it might climb up and throw you off, and **the fall can kill you**.
3. **Ride it outdoors (E).** It walks and flies as fast as a running player, with momentum like a real horse. Hold Jump to rise, and Crouch to sink. Flying uses stamina. When that runs out, it glides down safely.
4. **Give it saddlebags** (60 credits each, up to 8). Each one holds an item of any size, except bodies. Press **B** to put an item in or take one out, and **U** by the ship to unload everything. What you and its bags are carrying slows it a quarter as much as it would slow you.
5. **Keep it fed.** Riding makes it hungry, and heavy loads make it hungrier. It slowly grazes when nobody is riding it. For a quick meal, land and type `hay` at the terminal (50 credits) to fill the haynet on the outside of the ship.
6. **Put it back in its jar before you leave.** Use the empty jar near your pegasus. **If you leave it behind, it's gone for good.** The host can turn on `PutAwayWhenLeaving` to put pegasi in empty jars on the ship.

## Screenshots

**Riding one:**

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/riding-in-game.jpg)

**All 8 saddlebags:**

![A player on a pegasus wearing eight saddlebags](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/saddlebags-in-game.jpg)

**The haynet on the outside of the ship, half eaten:**

![A net with some hay left in it, hanging from a bracket on the ship](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/haynet-in-game.jpg)

**A pegasus in its jar** (taken before coats were added):

![A tiny white pegasus flying inside a glass jar with a green lid](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/jar-in-game.jpg)

**A carrot,** for taming wild ones:

![A carrot standing on its tip](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/carrot-in-game.jpg)

## Also

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/coats.jpg)

*Rendered in Blender, not taken in the game. The wings are shrunk, so you can see the coats.*

- **Every pegasus has its own name and coat:** bay, dapple grey, spotted, pinto, magical and many more. The coats are painted with code adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- **It wanders up to 40 m from its jar,** and goes back to it every 1 to 3 minutes. By itself, it stays out of water and quicksand, away from deadly places, and off the edge of the map. Scanning shows where your tame ones are, anywhere on the map.
- **Monsters go after the rider,** not the pegasus, but hits on the rider hurt it too. It can die for good, but it lands you safely first. Everything it was carrying drops there.
- **Watch the weather:** in a storm, lightning can strike it if you or its bags have metal scrap.
- **With [Company R&D](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/),** a pegasus you leave at the Company is still there when you come back.
- **Nearly everything has a setting.** If you'd rather start with a pegasus, turn on `NewJarsHaveAPegasus` before you buy a jar.

## Good to know

- **Everyone needs the mod, and the same version.** Settings aren't shared between players, so it's best if they match.
- **Its wings and tail can go through walls.** The rest of its body can't, unless it's stuck on the way home with no rider, or its jar is right next to a wall.

## Testing

Pegasus in a Jar has only been tested by automatic tests in the game, on Lethal Company v81, on one Windows PC, with **one player** (the host). **Nobody has played it by hand yet, and multiplayer hasn't been tested.** The full set of tests ran on the 0.1.0 code. 0.1.1 added LethalConfig and Coroner support; two of the tests and a smoke test were run for it.

### How a test run works

1. `tools/check_patches.ps1` checks that every game method the mod changes exists.
2. `sh tools/selftest.sh` copies the current build into a test profile in the mod manager that has only this mod and LethalLib (with `rnd`, the Company R&D build too), and starts the game through Steam with `--pegasus-selftest`. It won't start if the game is already open, or with less than 5.5 GB of memory free.
3. The mod's own test driver (`src/Pegasus/SelfTest*.cs`) hosts a LAN game on a throwaway save, lands, and does things a player would: opens the jar, mounts, rides and flies, loads and unloads the saddlebags, feeds it, lets it wander, and so on. It measures what happened (positions, speeds, slopes, health, items) and takes pictures.
4. It writes every check, passed or failed, to `BepInEx/Pegasus-selftest.txt` in the profile, and quits. The script prints that file.
5. `sh tools/reload_test.sh` is four launches in a row, with Company R&D: during a visit to the Company, the first one makes the game really crash, and the second loads the save and checks the pegasi. The third really quits, and the fourth checks again.

The smoke test for 0.1.1 is a separate automated run: start the game, reach the main menu, start a new save, land on Experimentation, die, let the ship take off, and be alive again in orbit (6 steps). It then reads the log for errors and exceptions.

| Test | Checks |
|---|---|
| Everything, with Company R&D: Experimentation and the Company, then another moon and back | 91 |
| The basics, without Company R&D | 55 |
| Coats, sitting, walls, saddlebags, food, hay, wild ones, health, dying, lightning and sounds | 134 |
| Staying out of hazards: made-up ones on Assurance, and real ones on March and Adamance | 40 |
| Really leaving with `PutAwayWhenLeaving` on while riding, then being fired | 20 |
| A real crash, and quitting, at the Company with Company R&D, then loading the save (four launches) | 41 |

Some of what was measured:

- **Sitting:** whichever way the rider looked, even straight behind, their hips faced exactly the same way as the pegasus, and their camera wasn't changed. Before, looking back turned the whole rider backwards.
- **Saddlebags:** it really picked up items, and loaded and unloaded the bags. Scrap was counted once. Company R&D kept an item from the bags of a pegasus left at the Company.
- **Throwing:** it threw its rider from 35.9 m, and the game's own fall damage makes that deadly. Dying was turned off for the test.
- **Lightning:** the game's own lightning hit the pegasus in the open. Under a roof, it hit the roof instead.
- **Hazards:** in 210 seconds of wandering, it was never in a hazard or over nothing. Without the new checks, many of the places on the ground it could have chosen were in hazards (143 of 297 near water on March).
- **Getting off on steep ground:** a player put straight on a steep slope slid 6.7 m or more in 1.5 seconds. Getting off there put them on gentler ground, and they didn't slide.

### Runs

| Date | Version | Other mods installed | Result |
|---|---|---|---|
| 2026-11-29 | First version | None, then Company R&D | 4 runs: 41/45, then 46/46, 47/47, and a pass with Company R&D. Fixed: new items count as indoors until picked up, so it didn't treat its jar as home; grazing lowered its head; it hovered instead of walking |
| 2026-11-29 | While features were added | None, or Company R&D | Many runs. Failures found and fixed include: the rider landing 5.1 m away after getting off, riders sliding off steep slopes, a throw that couldn't kill, and a lightning check under a rock that proved nothing |
| 2026-11-29 | Final 0.1.0 code, before the rider fix | None, or Company R&D | Every test passed: hazards 40/40, features 111/111, with Company R&D 91/91, leaving and being fired 20/20, crash and quit 10 + 10 + 11 + 10, without Company R&D 55/55 |
| 2026-11-29 | 0.1.0 (rider fix) | None | Riders faced backwards when they looked behind them. Fixed, then features 134/134. The other tests weren't run again: the fix only changes which way riders face |
| 2026-12-01 | 0.1.1 | None | Features 134/134, without Company R&D 55/55 |
| 2026-12-01 | 0.1.1 | LethalConfig, Coroner, Company R&D 0.5.4, Crew Expendable 0.1.2, Collider Fix 0.1.1, Firing & Team Wipe Patcher 0.1.1 | Smoke test: 6 of 6 steps, 0 errors, 0 exceptions. All 38 settings were registered with LethalConfig, and Coroner loaded the pegasus death lines |

### Not tested

- playing with other people
- how riding feels, and how the sounds sound (nobody has played it by hand yet)
- monsters attacking or grabbing riders
- most other moons, modded moons, and real flooding
- mods that replace player models
- being fired with pegasi at the Company, or quitting or crashing anywhere else
- the haynet with mods that change the ship, and unusual items in the bags
- big modpacks
- the Coroner death lines in a real death (being thrown off, falling off, lightning): they were loaded, but none of those deaths has happened in a test
- the LethalConfig menu itself, opened and changed by hand

**If something breaks,** please [report it on GitHub](https://github.com/9-7-8/LC_PegasusInAJar/issues) and include your `LogOutput.log`. Check it for anything private first.

## Credits and licence

The code is GPL-3.0, and it's [on GitHub](https://github.com/9-7-8/LC_PegasusInAJar). The models have their own licences:

- [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed
- [Transparent Glass Jar with Green Lid](https://sketchfab.com/3d-models/transparent-glass-jar-with-green-lid-3d-model-0f55d1afad3c4e6bb4537587de2110d9) by Cygnos, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed
- [Bag](https://poly.pizza/m/Wq1JPPqHZS) by Quaternius, CC0, changed
- Coat colours adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats) by 9-7-8, used with permission

CREDITS.md, inside the download, says what was changed. This is an unofficial fan mod, not connected to the game's developer. Most of it was made with Claude, an AI.

## Making a video?

**We'd love to see our mods in YouTube videos!** If you use one, please [open an issue on GitHub](https://github.com/9-7-8/LC_PegasusInAJar/issues/new) and leave us a comment with the link, so we can watch it.

<details>
<summary>Every test run (35)</summary>

Launches that never started (not enough memory) aren't listed. The crash and quit test is four launches; where the records give them together, they're one row.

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

</details>
