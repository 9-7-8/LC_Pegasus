# Pegasus

A Lethal Company (v81) mod: **a pegasus you tame and ride outdoors.** Tame a wild one, give it saddlebags, and fly your scrap from the main entrance to the ship. A rideable, flying mount that comes when you whistle and travels with the ship as a figurine.

![A player gliding on a pegasus with its wings spread, high above Experimentation](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/gliding-in-game.jpg)

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/riding-in-game.jpg)

*Both were taken in the game by automatic tests. The second one used an extra light. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](CREDITS.md).*

## What you get
- **Wild pegasi on every moon** (1 to 3, more on riskier moons, never at the Company). Feed one a **carrot** (30 credits) to tame it. Or jump on and hope: it may climb and throw you off. The landing always hurts, and one throw in ten kills.
- **Ride it outdoors (E).** It is as fast as a running player, on the ground and in the air. Hold Jump to rise and Sprint to sink. Diving picks up speed, climbing loses it. Flying uses stamina; when that runs out, it glides down.
- **It stays where you get off, and comes when you whistle (K)**, from up to 150 m.
- **Saddlebags** (60 credits each, up to 8). Each holds one item of any size, except bodies. **B** puts an item in or takes one out. **U** by the ship puts everything in the ship.
- **It flies you by itself.** With Ship homing and Main door homing, **H** flies you back into the ship and **J** to the facility's main entrance. Research them with Company R&D, or buy them at the terminal (200 each).
- **Three upgrades for every pegasus on the ship:** Swift wings (flies faster), Strong back (eats less, weight slows it less) and Hardy heart (more health). Research them with Company R&D, or buy them at the terminal.
- **Keep it fed.** Riding makes it hungry. It grazes outdoors when nobody rides it. Type `hay` at the terminal (50 credits) to fill the haynet inside the ship. Hay also calls each wild pegasus once for a meal, which makes it easier to tame.
- **It comes along as a figurine.** When the ship takes off, every tame pegasus becomes a little figurine on the ship's floor, its bags are unloaded into the ship, and it wakes up once you land.
- **Every pegasus has its own name and coat**: bay, dapple grey, spotted, pinto, magical, rare pure black and pure white, and many more.
- **It can be hurt, and it can die for good.** Hits on the rider hurt it too. In a storm, lightning can strike it if you or its bags carry metal scrap. A dying pegasus lands you safely first.
- **Scan** outdoors or in the ship to see where your tame pegasi are, with their food and health.

The [wiki](wiki/Home.md) explains everything (spoilers), including [playing together](wiki/Playing-Together.md) and [problems and fixes](wiki/Problems-and-Fixes.md).

<details>
<summary>Spoiler: every coat in one picture (part of the fun is finding them yourself)</summary>

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/coats.jpg)

*Rendered in Blender, not taken in the game. The wings are shrunk, so you can see the coats. Same model credit as above.*

</details>

## What it needs
- Lethal Company v81, BepInEx 5 and [LethalLib](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/).
- **Everyone needs the mod, in the same version.** Settings aren't shared between players, so it's best if they match.

Works with:
- **[LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/):** every setting in its in-game menu.
- **[Coroner](https://thunderstore.io/c/lethal-company/p/EliteMasterEric/Coroner/):** deaths a pegasus causes get their own lines on the performance report.
- **[Company R&D](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/):** the upgrades and both homings are research projects paid in scrap. A pegasus you leave at the Company is still there when you come back, and has been fed. Taming and saddlebags can be research too (two settings, off by default).
- **[Store Sections](https://github.com/9-7-8/LC_StoreSections):** everything Pegasus sells gets its own PEGASUS section in the store.
- **[ShipInventoryUpdated](https://thunderstore.io/c/lethal-company/p/LethalCompanyModding/ShipInventoryUpdated/):** with its chute on the ship, U and take-off put the bags' items straight into the ship inventory.

## Settings
Nearly everything has a setting: speed, flying time, prices, hunger, how many wild pegasi each moon has, taming and throw chances, how far your whistle carries, whether pegasi come along as figurines, and your own keys. They are in the BepInEx config file (`nine78.pegasusinajar.cfg`), or in LethalConfig in game. The host's settings count for everything the host decides. The full table is in [DEVELOPERS.md](DEVELOPERS.md#settings) and on the [wiki](wiki/Settings.md).

## Install
Install it from [Thunderstore](https://thunderstore.io/c/lethal-company/p/9_7_8/PegasusInAJar/) with a mod manager (the package is still named PegasusInAJar), or download the zip from [Releases](https://github.com/9-7-8/LC_Pegasus/releases). Saves and settings from Pegasus in a Jar carry over: each old jar is paid back, and a full one becomes a figurine of its pegasus ([details](wiki/Old-Jars.md)).

## Known limits
- Its wings and tail can go through walls.
- It can't go inside the facility. A figurine can be carried in, but only wakes on the ship's floor or outdoors.
- With `FigurinesWhenLeaving` off, a pegasus left outdoors is gone for good (except at the Company with Company R&D).
- The whistle and the other Pegasus keys are set in the settings, not in the game's controls menu, and don't work on a gamepad.
- Pegasi are saved in orbit, like the ship. A crash or quit on a moon rolls them back to the last save.
- Mods that change the inside of the ship may put the haynet in the wrong place. Mods that replace player models may not sit right. Neither has been tested.

## Testing
Tested with the mod's own automated in-game tests with one player, and with two copies of the game over LAN on one PC. Two people have played it together once, on an early version: taming a wild pegasus and the figurine both worked. Flying by itself to the ship or the main entrance, the upgrades, dive speed and the idle moves have no recorded test run in the game yet. Also not tested: monsters attacking riders, most other moons, and big modpacks. Want to help? See [how to test](https://9-7-8.github.io/LC_Pegasus/test-logs/HOW-TO-TEST.html).

## Licence and credits
The code is GPL-3.0, see [LICENSE](LICENSE). The horse model isn't, and the saddlebag is CC0; see [CREDITS.md](CREDITS.md):

- "Pegasus" by Erina eka syaharani, CC BY 4.0, changed (skeletons joined, at most 4 bones per vertex, new body texture layout, new animations).
- "Bag" by Quaternius, CC0.
- Coat colours adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- Carrot, haynet, wing texture and sounds are made with code for this mod.

Nothing from the game is included. This is an unofficial fan mod, not connected to the game's developer.

Developers: how it works, the patched game methods, the public API and every test run are in [DEVELOPERS.md](DEVELOPERS.md).
