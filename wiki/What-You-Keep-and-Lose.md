# What you keep and lose

> **Spoilers:** this page explains how everything works.

**In short: your pegasus is only safe in its jar on the ship**, or at the Company if you have [Company R&D](Staying-at-the-Company.md).

## When the ship leaves
| Where it is | Most moons, or the Company without Company R&D | The Company with Company R&D |
|---|---|---|
| In its jar, on the ship | You keep it | You keep it |
| In its jar, left outside the ship | **Gone for good** | Both stay there |
| Outdoors, with its jar outside too | **Both gone for good** | Both stay there |
| Outdoors, with its empty jar on the ship | **The pegasus is gone for good**, unless `PutAwayWhenLeaving` is on. You keep the jar | It stays there. You keep the jar |
| You're riding it | **The pegasus is gone for good**, unless `PutAwayWhenLeaving` is on and there's an empty jar in the ship | It stays there |

There's no warning when the ship leaves without it.

## Putting pegasi away when you leave
**The host can turn on `PutAwayWhenLeaving`, so fewer get left behind.** It's off by default. See [Settings](Settings.md). With it on, pegasi that are still outdoors when the ship leaves go into **empty jars in the ship**, one in each:
- A pegasus's own empty jar comes first. Then the pegasi nearest the ship get any other empty jars.
- The jar has to be **in the ship itself**. One outside doesn't count.
- Any without a jar are left behind as usual.
- It also works if someone is riding the pegasus. The rider comes off, and isn't brought back to the ship.
- Everyone sees "Put away in an empty jar on the ship" when it happens.
- At the Company with Company R&D, it doesn't do anything, because pegasi stay there. Without Company R&D, it works there too.

## What else can happen
| What happens | Your pegasus |
|---|---|
| You die while riding it | You come off. It lands and wanders, then goes back to its jar |
| You die while carrying it in its jar | The game decides what happens to the jar. *Not confirmed* |
| The whole crew dies | One outdoors is lost (unless `PutAwayWhenLeaving` puts it away), except at the Company with Company R&D. The game decides what happens to jars. *Not confirmed* |
| You meet the quota | Nothing changes |
| You're fired | Company R&D's `KeepScrap` setting decides about any at the Company (you keep them by default). The game decides what happens to jars on the ship. *Not confirmed* |
| You quit in orbit, after the game has saved | You keep any in jars on the ship, and any staying at the Company |
| You quit or crash at the Company, with Company R&D after 0.5.2 | **Everything goes back to the last save in orbit,** including pegasi and jars. See below |
| You quit or crash at the Company, with Company R&D 0.5.2 or earlier | Jars left there can be lost or doubled. *Not confirmed* |
| You quit or crash on another moon, or at the Company without Company R&D | Everything should go back to the last save in orbit. *Not confirmed* |
| You delete the save | All of them are deleted with it |

**We tested quitting and crashing at the Company** with one player, on v81. We used a Company R&D build after 0.5.2. One pegasus was in its jar in the ship, and another was outdoors at the Company by its empty jar. We swapped them over, then crashed the game and loaded the save again. Then we did it all again, but quit using the same code as the game's menu. Both times, **each pegasus was back where it was, with the same name and coat, and only one of each**. Both jars came back too.

*Not confirmed* means it depends on the game itself, and hasn't been tried.

## What it remembers
Its **name, coat number and stamina**. Stamina doesn't change while it's in its jar or staying at the Company.
