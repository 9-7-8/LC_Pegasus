# Health and danger

> **Spoilers:** this page explains how everything works.

Every tame pegasus has health. You can see it while you're riding, or when you scan.

| What happens | What it does to the pegasus |
|---|---|
| Its rider gets hit | It loses the same amount of health. It starts with 100% |
| Its rider dies instantly, without taking damage first (some monsters do this) | Nothing |
| A monster grabs its rider, or a kidnapper fox pulls them | Nothing. The rider comes off (see Falling off, below) |
| Another player hits its rider | Nothing, unless `CrewCanHurtIt` is on |
| Lightning strikes it | It loses 80% |
| Nobody is riding it | Only lightning can hurt it |

**It heals 5% a minute** while it's more than half full. It doesn't heal as a [figurine](Item-Pegasus-Figurine.md).

## If it dies
**It's gone for good.**
- **If it's in the air, it glides down first,** so you land safely. It can't go back up, and you can still steer.
- **Everything in its saddlebags, and the bags themselves, drop where it died.** You can pick them up and use the bags again.

## Lightning
On stormy moons, **lightning can strike the pegasus if its rider is carrying metal scrap, or there's some in its [saddlebags](Item-Saddlebag.md).** If it's in the bags, that can happen even when nobody is riding.
- **Metal that isn't scrap doesn't put the pegasus at risk.** For example, a shovel in a bag is never a target. If its rider carries one, lightning can still strike the rider as usual.
- **Lightning never targets the bags themselves,** and what's inside them is safe.
- **It uses the game's normal timing.** If the metal scrap is in a bag, its rider and anyone within 30 m see "Lightning is about to strike the pegasus! Take the metal scrap out of its bags!". If its rider is carrying it, they get the game's own warning instead.
- **Anyone close by is hurt or killed by the strike, as usual.**

**A healthy pegasus survives one strike, but a hurt one might not.** On stormy days, leave the metal scrap behind, or get it off the pegasus as soon as you can.

## Falling off
**Falling off a pegasus can't kill you, unless a wild one throws you** (since 0.3.0). If something takes you off in the air (a monster grabbing you, the ship taking off while you ride outdoors, or anything else), your landing hurts like a normal fall, but at most 80 health, and it always leaves you alive with at least 1 health.

**A wild one's throw is different.** A failed taming throw always hurts, and 10% of throws kill you (`ThrowDeathChance`). See [Wild pegasi](Wild-Pegasi.md).

## Monsters
**Monsters go after the rider, never the pegasus.** They can still attack or grab you while you're riding. *How each monster acts around a rider hasn't been tested.*

## With Coroner
With [Coroner](https://thunderstore.io/c/lethal-company/p/EliteMasterEric/Coroner/) installed, deaths a pegasus causes get their own lines on the performance report (from 0.1.1):

- **Thrown off while taming a wild one**, when the host's roll said this throw kills (10% by default, `ThrowDeathChance`).
- **Falling off a tame one** high up. Since 0.3.0 that fall itself can't kill you, so you should rarely see this line.
- **Lightning** that strikes a pegasus kills you close by. *Only the host's game can tell this one; other players' deaths from it show Coroner's usual line.*

Without Coroner, nothing changes.
