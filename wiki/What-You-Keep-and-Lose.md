# What you keep and lose

> **Spoilers:** this page explains how everything works.

**In short: when the ship takes off, every tame pegasus comes with you as a little [figurine](Item-Pegasus-Figurine.md)** on the ship's floor, and wakes up again once you've landed. That's the setting `FigurinesWhenLeaving`, on by default. At the Company with [Company R&D](Staying-at-the-Company.md), ones outdoors stay there instead, and are fed while you're away.

## When the ship leaves
| Where it is | Most moons, or the Company without Company R&D | The Company with Company R&D |
|---|---|---|
| Standing inside the ship | It becomes a figurine. You keep it | The same |
| Outdoors, with `FigurinesWhenLeaving` on (the default) | It becomes a figurine on the ship's floor. You keep it | It stays there, and is fed while you're away |
| Outdoors, with `FigurinesWhenLeaving` off | **Gone for good** | It stays there |
| You're riding it, outdoors | You come off, and it becomes a figurine (with the setting off, **it's gone for good**). The fall can't kill you | It stays there |
| You're riding it, inside the ship | You come off, and it becomes a figurine | The same |
| A figurine left inside the facility | **Gone for good**, like any tool left behind | The same |

- **Anything in its saddlebags is unloaded onto the ship's floor** as it becomes a figurine, as if you'd pressed U. Empty bags stay on it.
- **If it's left behind,** its bags are lost with it, and anything in them is dropped where it stood. At the Company with Company R&D, that's kept on the ground there, like anything else you leave. We tested that with one player and one item: it was still there after a trip to another moon, and there was only one of it.
- **Hay left in the haynet always disappears.** The haynet itself stays for good once you've bought hay, even if you're fired.
- **A wild pegasus is gone** when the ship leaves, and so is a dying or dead one.
- Everyone sees "Your pegasus is a figurine in the ship until it lands" when ones from outdoors are brought in.

**`FigurinesWhenLeaving` is the host's setting.** Turn it off if you'd rather have to bring your pegasus back yourself: then only ones inside the ship become figurines. See [Settings](Settings.md).

![Two pegasus figurines on the ship floor after take-off](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/figurines-in-game.jpg)

## What else can happen
| What happens | Your pegasus |
|---|---|
| It dies | **It's gone for good.** Its saddlebags and everything in them drop where it died. See [Health and danger](Health-and-Danger.md) |
| You die while riding it | You come off. It stays where it is |
| The whole crew dies | The ship still takes off, so it becomes a figurine as usual, and figurines are kept (they aren't scrap). *Not confirmed* |
| You meet the quota | Nothing changes |
| You're fired, with figurines on the ship | **Those figurines and their pegasi are lost**, like everything else on the ship. Tested with one player, without Company R&D, before 0.3.0 |
| You're fired, with pegasi at the Company | Company R&D's `KeepScrap` setting decides (you keep them by default). *Not confirmed* |
| You quit in orbit, after the game has saved | You keep every figurine on the ship, and any staying at the Company |
| You quit or crash at the Company, with Company R&D 0.5.3 or later | **Everything goes back to the last save in orbit,** including pegasi. See below |
| You quit or crash on another moon, or at the Company without Company R&D | Everything should go back to the last save in orbit. *Not confirmed* |
| You load a save from before 0.3.0 | Its jars are paid back, and full ones become figurines. See [Old jars](Old-Jars.md) |
| You delete the save | All of them are deleted with it |

**We tested quitting and crashing at the Company** with one player, on v81, before 0.3.0 (pegasi were still kept in jars then). We used a Company R&D build between 0.5.2 and 0.5.3. One pegasus was in the ship, and another was outdoors at the Company. We swapped them over, then crashed the game and loaded the save again. Then we did it all again, but quit using the same code as the game's menu. Both times, **each pegasus was back where it was, with the same name and coat, and only one of each**.

*Not confirmed* means it depends on the game itself, and hasn't been tried.

## What it remembers
Its **name, coat number, stamina, food, health and number of saddlebags**. Its stamina, food and health don't change while it's a figurine. One staying at the Company with Company R&D is at full food when you come back.
