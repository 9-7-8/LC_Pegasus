# Saddlebag

> **Spoilers:** this page explains how everything works.

![A pegasus wearing eight saddlebags, with a rider](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/saddlebags-in-game.jpg)

*Taken in the game (v81) by an automatic test, with an extra light. The horse is from [Pegasus](https://sketchfab.com/3d-models/pegasus-2e52fb6f83d145d09e8e32d57d24b404) by Erina eka syaharani, [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), changed for this mod. The bags are [Bag](https://poly.pizza/m/Wq1JPPqHZS) by Quaternius (CC0).*

![A saddlebag on the ground](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/saddlebag-item-in-game.jpg)

*Taken in the game (v81) with an extra light.*

**What it does:** each saddlebag lets a pegasus carry one more item. A pegasus starts with none, and can wear up to 8.

| | |
|---|---|
| Price | 60 credits each, so 480 for all 8 |
| Where to get it | The ship's store. If the host sets `SaddlebagSoldBy` to CompanyRnD (it's Store by default), with Company R&D: research it at the Company (after Pegasus taming), then buy it in CRD STORE |
| Weight | 3 lb while you're carrying it. Once it's on a pegasus, only what's inside counts |
| Is it scrap? | No. It isn't worth anything to the Company |
| Upgrades | None |
| Uses | It stays on the pegasus, even as a figurine. You can't take it off again |

## Putting one on
Hold it within 5 m of a tame pegasus, or while riding one, and left click. The prompt is "Put on pegasus : [LMB]". Wild pegasi can't wear them.

## Using them
Look at the pegasus from close by, or ride it. The prompts tell you which keys work. You can change both keys in the [settings](Settings.md).

| Key | What it does |
|---|---|
| B, while holding an item ("Put in saddlebag : ") | Puts it in an empty bag |
| B, with empty hands ("Take item out : ") | Takes out the last item you put in, and puts it on the ground beside the pegasus |
| U ("Put in ship : ") | Puts everything onto clear places on the ship's floor. With ShipInventoryUpdated installed and its chute on the ship, everything the chute would take goes straight into the ship inventory instead, and the rest onto the floor. The pegasus has to be within 12 m of the ship, and the ship has to be landed and not leaving |

- **Anyone can use them:** stand within about 6 m, or ride the pegasus. You don't need to own it.
- **Each bag holds one item of any size,** including two-handed ones. **Bodies don't fit.**
- **Items in the bags are hidden,** and nobody can pick them up until they're taken out.
- **Their weight slows the pegasus and makes it hungrier,** just like what its rider is carrying. See [Riding and flying](Riding-and-Flying.md) and [Food and the haynet](Food-and-Haynet.md).
- **Scrap you unload counts as collected, once.** If you put it back in a bag, it stops counting until you unload it again. The player who unloads it gets the credit.
- **When the ship takes off,** what's in the bags is unloaded onto the ship's floor for you, as the pegasus becomes a [figurine](Item-Pegasus-Figurine.md). Empty bags stay on.
- **Lightning never targets the bags,** but metal scrap in them can make it strike the pegasus. See [Health and danger](Health-and-Danger.md).
- **If the ship leaves without the pegasus** (`FigurinesWhenLeaving` off), its bags and what's in them are gone too. See [What you keep and lose](What-You-Keep-and-Lose.md).
- **If it dies,** the bags and everything in them drop where it died, and you can use the bags again.

## Messages
| Message | Why you see it |
|---|---|
| "There's no pegasus close enough" | You used a saddlebag, but there's no pegasus within 5 m |
| "You need to tame it first" | It's wild |
| "It can't carry any more saddlebags" | It already has 8 |
| "It doesn't have any saddlebags" | You pressed a bag key, but it isn't wearing any |
| "Its saddlebags are full" | Every bag has an item in it |
| "Its saddlebags are empty" | There's nothing to take out or unload |
| "That won't fit in a saddlebag" | It's a body, or an item that has been used up |
| "Bring it closer to the ship" | It's more than 12 m from the ship, or the ship isn't landed |
