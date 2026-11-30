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

**Tested:** automatic tests with one player on v81, on Experimentation, Assurance, March, Adamance and at the Company, with and without Company R&D. They included a real crash, quitting and being fired.

**Not tested yet:**
- playing with other people
- monsters attacking or grabbing riders
- most other moons, modded moons, and real flooding
- how riding feels and how the sounds sound (nobody has played it by hand yet)
- mods that replace player models
- being fired with pegasi at the Company, or quitting or crashing anywhere else
- big modpacks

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
