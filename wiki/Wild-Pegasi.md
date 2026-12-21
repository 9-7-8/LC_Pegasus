# Wild pegasi

> **Spoilers:** this page explains how everything works.

**Wild pegasi wait outdoors on every moon.** Tame one, and it's yours.

## Where they are
**Every time you land, wild pegasi are waiting,** except at the Company. They turn up on any moon that has outdoor monster points, including modded ones. **Riskier moons have more:**

| Risk level | Wild pegasi |
|---|---|
| D, C, B, A | 1 |
| S, S+ | 2 |
| S++, S+++ | 3 |
| Anything else | 1 |

The host can change these, and choose the number for each moon with `MoonCounts`. See [Settings](Settings.md).

Each starts at one of the moon's outdoor monster points with enough room, away from [hazards](Wandering-and-Scanning.md), at least 50 m from the ship if there is one, and away from the other pegasi. It wanders like a tame one, and goes back to where it started. **Scanning doesn't show wild ones,** so you have to spot it yourself. They don't get hungry, and hits on their riders don't hurt them. If you don't tame it, it's gone when the ship leaves.

## Calling them with the haynet
**Once the ship's [haynet](Food-and-Haynet.md) has hay in it, wild pegasi come to it from anywhere outdoors on the moon** while the ship is landed (not at the Company). Each one:
- walks or flies to the ship, into the ship, and eats a meal: **an eighth of a full net** (a quarter of what an empty pegasus eats);
- is then **easier to tame**: the meal counts as one more try, so the next chance goes up by 15% (25% becomes 40%);
- then goes back out and **waits just outside the ship's door**, wandering around there instead of where it was found.

Each wild one comes for one meal only. Nobody can be riding it at the time. The host can turn this off with `HaynetCallsWildOnes`. See [Settings](Settings.md).

## Taming one
**Taming can be made a Company R&D research project.** If the host sets `TamingUnlockedBy` to CompanyRnD (it's Free by default), the crew has to research Pegasus taming first. Until then, nobody can jump on a wild pegasus or tame one with a carrot: you see "Research Pegasus taming with Company R&D first". Without Company R&D, taming is always open.

**The safe way:** use a [carrot](Item-Carrot.md) close to it. It always works.

**The risky way:** look at it from close by and press E ("Jump on : [E]").
1. **It bucks for about 2.5 seconds.** It has already been decided whether it will be tamed, but you can't tell yet.
2. **If it's tamed,** you hear a snort about a second later, and you're riding it.
3. **If it isn't,** it climbs 18 to 34 m, bucks again for about a second, and **throws you off. The landing always hurts, and 10% of throws kill you.**

The host decides when you jump on whether this throw would kill (the setting `ThrowDeathChance`, 10% by default), so it's the same for everyone. You can't tell which until you land.

| The throw | What happens when you land |
|---|---|
| One of the 10% | You die, from any height |
| Any other | You lose what the game's fall damage would take, at least 30 and at most 80 health, but **never enough to kill you** |

The game's own fall damage for flat ground: about 19 m takes 30 health, about 21 m takes 50, and about 27 m or more takes 80 here. These are worked out from the game's code and one measured fall. Momentum usually carries it 1 or 2 m higher than it meant to go, and you fall further if the ground below is lower.

- **The first try has a 25% chance.** Each time it throws someone off, the next chance goes up by 15%: 40%, 55%, 70%, 85%, then 100%. It counts everyone's tries.
- **You can jump off early:** press E while it's less than about 5 m up. You come off where you are, so there's a small drop. **That doesn't count as a try**, so the chance doesn't go up.
- **After anyone comes off, it needs 15 seconds** before anyone can get on again.
- **If it doesn't get tamed, it flies straight back to where the ride began,** lands there, and stays around that spot. So after being thrown off, look for it where you jumped on.

Once it's tame, it has a [name](Creature-Pegasus.md), and it's yours. It stays where you get off it, comes when you [whistle](Wandering-and-Scanning.md), and comes along as a [figurine](Item-Pegasus-Figurine.md) when the ship leaves.

## Messages
| Message | Why you see it |
|---|---|
| "Hold on!" | You've just jumped on a wild one. The control tips at the top right say "Jump off while it's low : [E]" |
| "It's too high to jump off now" | It's more than about 5 m up |
| "Give it a moment to calm down" | Someone has just come off it |
| "You need to tame it first" | You tried to give a wild one a saddlebag |
| "Research Pegasus taming with Company R&D first" | Company R&D is installed, the host set `TamingUnlockedBy` to CompanyRnD, and the crew hasn't researched Pegasus taming yet |
