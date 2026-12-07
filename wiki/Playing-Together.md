# Playing together

> **Spoilers:** this page explains how everything works.

**Two people have played it together once, on 0.2.0** (taming and the figurine worked). Most of this page comes from the code, and the 0.3.0 changes (the whistle, staying put, figurines when leaving) haven't been checked with two players yet.

- **Everyone needs the mod, and the same version.**
- **Pegasi belong to the whole crew.** Anyone can ride any pegasus that nobody else is riding, use its saddlebags, or feed it. Anyone can buy hay. There are no owners.
- **One rider each.** If two players try to get on together, the first one the host hears from gets it.
- **Who moves it:** the rider's game moves it, and everyone else sees it catch up. While nobody is riding, the host's game moves it.
- **Who decides:** the host decides who rides, what's in each saddlebag, hunger and health, whether wild ones turn up or get tamed, how much hay there is, and what gets saved. Saved pegasi are in the host's normal game save. Another host needs a copy of that save, and Company R&D's save too if any are staying at the Company. *Moving a save to another host hasn't been tried.*
- **Joining late:** your game asks the host about each pegasus and figurine, and keeps asking until it knows. You can't ride one until then.
- **If the rider disconnects:** within about a quarter of a second of the host's game noticing, they come off. Then it stays where it is.
- **If someone grabs or teleports the rider:** they come off.
- **The scan** shows every tame pegasus, to every player who scans outdoors or in the ship.
- **Whistling:** anyone can whistle, and every tame pegasus within the host's `WhistleRange` of that player comes. Everyone nearby hears it. Each player picks their own `WhistleKey`.
- **Taming:** failed tries count for the whole crew, so the next person has a better chance.
- **Hits:** by default, a crewmate hitting the rider doesn't hurt the pegasus. The rider's own `CrewCanHurtIt` setting decides.

## Whose settings count?
| Settings | Whose |
|---|---|
| Wandering, `FigurinesWhenLeaving` and `WhistleRange` | The host's |
| How fast it gets hungry, grazes and heals, what a carrot gives, and lightning damage | The host's |
| The price of hay | The host's. The terminal shows your own, so they should match |
| Everything in Wild pegasi | The host's |
| `WhistleKey`, `BagKey`, `UnloadKey`, `Volume` and `CrewCanHurtIt` | Each player's own |
| Speed, weight, turning, climbing and flying time | The rider's |
| Rest, and how high it can go | The rider's, or the host's when nobody is riding |
| The prices of saddlebags and carrots | Everyone's should match |

Settings aren't shared between players yet, so **it's best if everyone's match**.
