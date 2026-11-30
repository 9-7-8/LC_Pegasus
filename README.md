# Pegasus in a Jar

A Lethal Company mod: **a pegasus you keep in a jar, and ride outdoors.** Tame a wild one, give it saddlebags, and fly your scrap from the front door to the ship. Keep it fed, and put it back in its jar when you're done.

**[Get it on Thunderstore](https://thunderstore.io/c/lethal-company/p/9_7_8/PegasusInAJar/).** It's the first release, and nobody has tried it with friends yet.

**[Read the wiki](wiki/Home.md)** for how everything works (spoilers!).

![A player gliding on a pegasus with its wings spread, high above Experimentation](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/gliding-in-game.jpg)

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/riding-in-game.jpg)

*Both were taken in the game by automatic tests. The second one used an extra light. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](CREDITS.md).*

![Twelve pegasi with different coats](https://raw.githubusercontent.com/9-7-8/LC_PegasusInAJar/main/docs/wiki-images/coats.jpg)

*Rendered in Blender, not taken in the game. The wings are shrunk, so you can see the coats. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](CREDITS.md).*

## What's in it

- **Wild pegasi:** any outdoor moon might have one, and riskier moons are likelier to. Feed it a carrot to tame it, or jump on and hope. It might climb up and throw you off, and **the fall can kill you**.
- **The jar:** open it outdoors to let your pegasus out, then use it again near your pegasus to put it back. It's a tiny pegasus, flying around in there.
- **Riding:** it moves as fast as a running player, on the ground and in the air, with momentum like a real horse. It can hover, but takes a while to stop. The weight of what you and its saddlebags are carrying slows it a quarter as much as it would slow you. Flying uses stamina.
- **Wandering:** it stays within 40 m of its jar, and goes back exactly to it every 1 to 3 minutes. By itself, it stays out of water and quicksand, away from deadly places, and off the edge of the map. If its jar is in a hazard, it hovers above it. Scanning shows where it is and how it's doing, anywhere on the map.
- **Saddlebags:** buy up to 8, and each holds one item, even a two-handed one. One key unloads them all into the ship.
- **Hunger:** riding makes it hungry, and heavy loads make it hungrier. It grazes when you're not riding. For more, buy hay for the haynet on the outside of the ship. At 0%, nobody can ride it.
- **Health:** hits on its rider hurt it, and it can die for good. If it's in the air, it lands you safely first. In storms, lightning can strike it if its rider or its bags have metal scrap.
- **Names and coats:** each one has a name and its own coat. Bay, dapple grey, spotted, pinto and magical ones can all turn up. The colours are painted with code adapted from [Procedural Horse Coats](https://github.com/9-7-8/Procedural-Horse-Coats).
- **With [Company R&D](https://github.com/9-7-8/company-rnd):** leave one at the Company, and it's still there when you come back.

**Leave one behind anywhere else, and it's gone for good.** The host can turn on a setting that puts pegasi into empty jars in the ship when you leave. It's off by default.

New jars are empty, so you need to find a pegasus. If you'd rather start with one, turn on `NewJarsHaveAPegasus`.

## Known problems

- Its wings can go through walls. The rest of its body can't, unless it's stuck on the way home with no rider, or its jar is right next to a wall. Its tail can too.

## What's been tested

Automatic tests on v81, with one player. **They all pass.** The last change only affects which way riders' bodies face. After that, only the test of coats, sitting and the rest (134 checks) was run again.

| Test | Checks |
|---|---|
| Everything, with Company R&D: Experimentation and the Company, then another moon and back | 91 |
| The basics, without Company R&D | 55 |
| Coats, sitting, walls, saddlebags, food, hay, wild ones, health, dying, lightning and sounds | 134 |
| Staying out of hazards: made-up ones on Assurance, and real ones on March and Adamance | 40 |
| Really leaving with `PutAwayWhenLeaving` on while riding, then being fired | 20 |
| A real crash, and quitting, at the Company with Company R&D, then loading the save (four launches) | 41 |

- **Sitting:** whichever way the rider looked, even straight behind, their hips faced exactly the same way as the pegasus, and their camera wasn't changed. Before, looking back turned the whole rider backwards.
- **Saddlebags:** it really picked up items, and loaded and unloaded the bags. Scrap was counted once. Company R&D kept an item from the bags of a pegasus left at the Company.
- **Throwing:** it threw its rider from 35.9 m, and the game's own fall damage makes that deadly. Dying was turned off for the test.
- **Lightning:** the game's own lightning hit the pegasus in the open. Under a roof, it hit the roof instead.
- **Hazards:** in 210 seconds of wandering, it was never in a hazard or over nothing. Without the new checks, many of the places on the ground it could have chosen were in hazards (143 of 297 near water on March).
- **Getting off on steep ground:** a player put straight on a steep slope slid 6.7 m or more in 1.5 seconds. Getting off there put them on gentler ground, and they didn't slide.

**Not tested:** other players, modded player models, monsters, most other moons, modded moons, real flooding, how riding feels, how the sounds sound, being fired with pegasi at the Company, quitting or crashing anywhere else, or a big modpack.

## Building it

- `dotnet build -c Release src/Pegasus`. The paths in the project file may need changing for your computer.
- The models' original downloads aren't in this repo. To rebuild the animations, get them from the links in [CREDITS.md](CREDITS.md), then use Blender 4.4 with scripts turned off (see the top of each script in `tools/`).
- `tools/make_wings.py` paints the wing texture with code alone. `tools/export_goods.py` makes the carrot and the haynet, and exports the saddlebag. `tools/coat_preview` paints coats without the game.

## Licence

The code is GPL-3.0, see [LICENSE](LICENSE). The horse and jar models aren't, and the saddlebag is CC0; see [CREDITS.md](CREDITS.md). This is an unofficial fan mod, not connected to the game's developer. Most of it was made with Claude, an AI.
