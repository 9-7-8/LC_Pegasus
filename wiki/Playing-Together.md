# Playing together

> **Spoilers:** this page explains how everything works.

**Nobody has tried this mod with other players yet.** This page comes from the code, and none of it has been checked with two players.

- **Everyone needs the mod, and the same version.**
- **Pegasi belong to the whole crew.** Anyone can open a jar, ride any pegasus that nobody else is riding, use its saddlebags, feed it, or put it in an empty jar. Anyone can buy hay. There are no owners.
- **One rider each.** If two players try to get on together, the first one the host hears from gets it.
- **Who moves it:** the rider's game moves it, and everyone else sees it catch up. While nobody is riding, the host's game moves it.
- **Who decides:** the host decides who rides, what's in each jar and saddlebag, hunger and health, whether wild ones turn up or get tamed, how much hay there is, and what gets saved. Saved pegasi are in the host's normal game save. Another host needs a copy of that save, and Company R&D's save too if any are staying at the Company. *Moving a save to another host hasn't been tried.*
- **Joining late:** your game asks the host about each jar and pegasus, and keeps asking until it knows. You can't ride one until then.
- **If the rider disconnects:** within about a quarter of a second of the host's game noticing, they come off. Then it wanders, and goes home when it's time.
- **If someone grabs or teleports the rider:** they come off.
- **The scan** shows every tame pegasus, to every player.
- **Taming:** failed tries count for the whole crew, so the next person has a better chance.
- **Hits:** by default, a crewmate hitting the rider doesn't hurt the pegasus. The rider's own `CrewCanHurtIt` setting decides.

## Whose settings count?
| Settings | Whose |
|---|---|
| Wandering, `NewJarsHaveAPegasus` and `PutAwayWhenLeaving` | The host's |
| How fast it gets hungry, grazes and heals, what a carrot gives, and lightning damage | The host's |
| The price of hay | The host's. The terminal shows your own, so they should match |
| Everything in Wild pegasi | The host's |
| `BagKey`, `UnloadKey`, `Volume` and `CrewCanHurtIt` | Each player's own |
| Speed, weight, turning, climbing and flying time | The rider's |
| Rest, and how high it can go | The rider's, or the host's when nobody is riding |
| The prices of jars, saddlebags and carrots | Everyone's should match |

Settings aren't shared between players yet, so **it's best if everyone's match**.
