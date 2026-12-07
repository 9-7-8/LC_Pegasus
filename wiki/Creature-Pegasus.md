# Pegasus

> **Spoilers:** this page explains how everything works.

![A player sitting on a pegasus](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/riding-in-game.jpg)

*Taken in the game (v81) by an automatic test, with an extra light. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. See [CREDITS.md](https://github.com/9-7-8/LC_Pegasus/blob/main/CREDITS.md) for the changes.*

![A pegasus standing with its wings folded](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/wings-folded.jpg)

*Rendered in Blender, not taken in the game. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod.*

**What it does:** one player at a time can ride it outdoors, on the ground and in the air, and in the ship. It can't go inside the facility. When you get off, it stays there, and it comes when you [whistle](Wandering-and-Scanning.md).

| | |
|---|---|
| Where to get one | [Tame a wild one](Wild-Pegasi.md). It's the only way |
| Is it dangerous? | It never attacks, but a wild one can throw you off, and the fall can kill you |
| Can it be hurt? | Yes, and it can die. See [Health and danger](Health-and-Danger.md) |
| Does it need feeding? | Yes. See [Food and the haynet](Food-and-Haynet.md) |
| What can it carry? | Its rider, with everything they're carrying. Each of its [saddlebags](Item-Saddlebag.md) (up to 8) holds one more item |
| Speed with a rider | A running player's speed, before weight. See [Riding and flying](Riding-and-Flying.md) |
| Speed by itself | Walking: 1.5 m a second, or 6 if it's going back to its spot or coming to a whistle and still more than 8 m away. Flying: 6 m a second, or 9 if it's going back or coming to a whistle |
| Upgrades | None |
| Collision shape | 1.2 m wide and 2.5 m tall (3.5 m with a rider) |
| Steps it can walk up | Up to about 0.6 m |

That shape is the middle of its body, which is what it stands on. **Its head and neck, and its rump, have their own shapes too, so they don't go into walls.** If it doesn't have room to turn, it steps away from the wall. If it still can't turn, its rider can back it out. Its wings can still go through things, and so can its tail. When nobody is riding it, it can also pass through things to get back to its spot if it's stuck, and its head can be in a wall if its spot is right next to one.

## What it's doing
| What you see | What it means |
|---|---|
| Standing | It isn't moving |
| Head down, grazing | Nobody is riding it, and it has stopped for a few seconds, or it's eating hay. It also gets food from grazing while it's walking or standing |
| Walking | It's moving slower than 3.5 m a second on the ground |
| Galloping | It's moving faster than that on the ground |
| Flapping, with its legs hanging down | It's hovering, or moving slowly in the air |
| Flapping, with its legs galloping | It's flying |
| Wings held open | It's sinking quickly, or gliding down because it's out of stamina, out of food or dying |
| Bucking | It's wild, and someone has jumped on |
| Lying down | It's dead |

## Sounds
You can hear its wings, its hooves, and when it eats. It neighs when it's hurt, or when someone jumps on a wild one, and it snorts when it's tamed. They're all made with code. Monsters can't hear them, and each player can change their own `Volume`.

## Names and coats
Each new pegasus gets one of these names. Names you already have aren't used again until every name has been taken:

Nimbus, Clover, Juniper, Thistle, Comet, Marzipan, Biscuit, Zephyr, Pudding, Cirrus, Bramble, Moth, Figgy, Halo, Sorrel, Dandelion, Mistral, Waffles, Aster, Teacup

You can't rename one yet. Each one also has a **coat number** that never changes. All its colours come from that number. See [Coats](Coats.md).
