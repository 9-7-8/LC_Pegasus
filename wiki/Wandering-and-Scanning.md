# Wandering and scanning

> **Spoilers:** this page explains how everything works.

![A pegasus standing with its wings folded](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/wings-folded.jpg)

*Rendered in Blender, not taken in the game. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod.*

When nobody is riding it, your pegasus looks after itself.

## A tame one stays where you leave it
- **Get off, and it stays right there.** If you got off in the air, it lands on the ground below and stays there. You see "It'll stay here. Whistle for it : [K]" (with your own whistle key).
- **Its spot** is where you last got off it, where it woke up from a [figurine](Item-Pegasus-Figurine.md), or where it came to when you whistled. If that spot is in water or another hazard, it picks the nearest safe place instead. If it's somewhere players can't reach, it picks the nearest place they can.
- **It doesn't wander off.** It stands at its spot. Standing there, it holds its head up and looks around, and every so often has a short graze (6 to 10 seconds) with its head down (see [Pegasus](Creature-Pegasus.md)). It [gets food](Food-and-Haynet.md) all the time it's on the ground by itself, except at the Company and in the ship.
- **It only leaves its spot to eat,** and then goes back:
  - **If it's hungry and there's hay,** it goes to the [haynet](Food-and-Haynet.md) if the net is close to it and to its spot.
  - **If it's starving,** it goes to find food wherever it is: the haynet if there's hay, otherwise grass outdoors. From the ship, it walks out of the door first. See [Food and the haynet](Food-and-Haynet.md).
- **In the ship, it stays put too.** It never walks out by itself, unless it's starving. There's no grass in the ship, so it doesn't graze there.

## Whistling for it
**Press K** (the setting `WhistleKey`; each player picks their own) to whistle.

| | |
|---|---|
| Key | `K` |
| Where you can whistle | Outdoors or in the ship, after the ship has landed. Not inside the facility |
| Who comes | Every tame pegasus within 150 m of you that nobody is riding (`WhistleRange`) |
| Where it goes | To about 2.5 m in front of you, on open ground. If something's in the way, beside or behind you (2.5 to 3.5 m away, never on top of you), or else where you're standing |
| How it gets there | On foot if there's a way, otherwise it flies |
| Then | It stays there. That's its new spot |
| How often | You can whistle once every 2 seconds |

- **Everyone nearby hears the whistle,** a short two-note call.
- **Inside the facility,** you see "Your pegasus can't hear you in here", and nothing comes.
- **Wild pegasi don't come.** Neither do dying or dead ones.

![A pegasus with saddlebags flying towards the player after a whistle](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/whistle-coming-in-game.jpg)

![The pegasus standing beside the player who whistled](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/whistle-came-in-game.jpg)

## Wild ones wander
A [wild pegasus](Wild-Pegasi.md) roams around where it was found.

- **Where it goes:** up to 40 m from where it was found in any direction, **including up**. It picks spots well inside that, walks if there's a short enough way, and otherwise flies. Sometimes it hovers in the air.
- **Going home:** it goes back **exactly** to where it was found every 60 to 180 seconds (a new random time each trip), and stays about 10 seconds. The trip can take a while too.
- **After a failed taming ride,** it flies back to where that ride began, and wanders around there instead.

## If it gets stuck
If it's stuck for about 5 seconds, it tries flying if that's safe, or goes somewhere else. If it's stuck while it's already flying, it passes through whatever is in the way, but only to somewhere players can reach. It never picks a place past a cave's walls or above its roof. If it's somewhere players can't reach for 15 seconds with nobody riding it, it's put back at its spot, or the nearest open outdoor spot.

## Staying out of hazards
**When nobody is riding it, it stays away from:**
- **water and quicksand,** including flood water as it rises
- **places that kill players or send them back,** such as past the edge of the map
- **edges:** where it lands needs ground on every side, no more than about 2.5 m up or down (a wall doesn't count as an edge)
- **anywhere with no safe ground below it**

It stays about 1.5 m away from hazards when it chooses where to stop, and checks the whole way there first. It can fly across above water, but doesn't stop above it.
- **If it ends up in a hazard,** it goes to the nearest safe place it can find, and a tame one stays there. If it can't find one, it hovers above the hazard. This can happen if the water rises, or if you get off it there.
- **If you get off while it's moving towards one,** it stops.
- **If its spot is in a hazard,** it hovers about 2 m above that hazard, right over its spot. It moves up or down with the water. Once the spot is safe again, it goes back exactly to it.
- **Going back to its spot always works.** If there isn't a safe way to walk, it flies, and then it can cross above anything.
- **This doesn't stop riders.** You can still ride it anywhere.

It only knows about hazards made the way the game makes them. A modded moon might have others.

## Scanning
When you scan (right click by default) **outdoors or in the ship**, you see **the name, distance, food and health of every tame pegasus anywhere on the map**, for 5 seconds. [Wild ones](Wild-Pegasi.md) don't show, and neither do dead ones. It shows through walls. If one is off screen, its label is at the edge, on the side it's on. **Scanning from inside the facility doesn't show them.**
