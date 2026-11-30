# Pegasus in a Jar

A Lethal Company mod: **a pegasus you keep in a jar, and ride outdoors.** Fly from the front door to the ship, or just enjoy the view. When you're done, put it back in its jar.

**This is an early version, and it isn't on Thunderstore yet.** Lots of it isn't made yet, and nobody has tried it with friends.

**[Read the wiki](wiki/Home.md)** for how everything works (spoilers!).

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/coats.jpg)

![A pegasus gliding with its wings open](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/gliding.jpg)

*Both are rendered in Blender, not taken in the game. The wings in the first one are shrunk, so you can see the coats. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](CREDITS.md).*

## What works now

- **The jar:** open it outdoors to let your pegasus out, then use it again near your pegasus to put it back. It's a tiny pegasus, flying around in there.
- **Riding:** it moves as fast as a running player, on the ground and in the air, with momentum like a real horse. It can hover, but takes a while to stop. Weight slows it a quarter as much as it would slow you. Flying uses stamina.
- **Wandering:** it stays within 40 m of its jar, and goes back exactly to it every 1 to 3 minutes. Scanning shows where it is, anywhere on the map.
- **Names and coats:** each one has a name and its own coat. Bay, dapple grey, spotted, pinto and magical ones can all turn up. The colours are painted with code adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- **With [Company R&D](https://github.com/9-7-8/company-rnd):** leave one at the Company, and it's still there when you come back.

**Leave one behind anywhere else, and it's gone for good.** The host can turn on a setting that puts pegasi into empty jars in the ship when you leave. It's off by default.

## What's coming

Wild pegasi to tame (or be thrown off by), carrots, hunger, a haynet, saddlebags, health, lightning and sounds. Until there are wild ones, every new jar comes with a tame pegasus.

## Known problems

- Its wings can go through walls. The rest of its body can't, unless it's stuck on the way home with no rider, or its jar is right next to a wall. Its tail can too.

## What's been tested

Automatic tests on v81, with one player, on Experimentation and at the Company. The latest run, which also had Company R&D, passed all 87 checks. They include getting off beside a steep slope. In an earlier run, a player slid 7.2 m in 1.5 seconds on a 56-degree slope. Getting off now uses gentler ground when there is some, and the rider didn't slide. Four more launches tested a real crash, and quitting, at the Company with both mods. After loading the save, no pegasi were lost or doubled. Another test passed all 20 checks. It really left Experimentation with `PutAwayWhenLeaving` on and a player riding, then fired the crew. The coats, the sitting pose and staying out of walls passed all 26 checks in their own test, including turning round next to a wall and backing out of a dead end. Not tested: other players, other moons, being fired with pegasi at the Company, quitting or crashing anywhere else, or a big modpack.

## Building it

- `dotnet build -c Release src/Pegasus`. The paths in the project file may need changing for your computer.
- The models' original downloads aren't in this repo. To rebuild the animations, get them from the links in [CREDITS.md](CREDITS.md), then use Blender 4.4 with scripts turned off (see the top of each script in `tools/`).
- `tools/make_wings.py` paints the wing texture with code alone.

## Licence

The code is GPL-3.0, see [LICENSE](LICENSE). The horse and jar models aren't; see [CREDITS.md](CREDITS.md). This is an unofficial fan mod, not connected to the game's developer. Most of it was made with Claude, an AI.
