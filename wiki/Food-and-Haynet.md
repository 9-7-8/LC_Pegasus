# Food and the haynet

> **Spoilers:** this page explains how everything works.

![The haynet inside the ship, filled with hay, by the file cabinet](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/haynet-ship-in-game.jpg)

A tame pegasus gets hungry. **At 0% food, nobody can ride it.** You can see its food while you're riding it, or when you scan.

## What changes its food
| What it's doing | Food |
|---|---|
| Being ridden, with no weight | Loses 12% a minute |
| Being ridden, with 200 lb (what its rider is carrying, plus its [saddlebags](Item-Saddlebag.md)) | Loses 24% a minute. More weight uses even more |
| On the ground by itself, outdoors, not at the Company | Gains 50% over a whole trip. That's about 12 minutes, from landing to midnight |
| Flying by itself, standing in the ship, or outdoors at the Company | Loses 2% a minute |
| A figurine, while the ship is away | Nothing changes |
| Left at the Company with Company R&D | It's fed while you're away: back at full food when you return. See [Staying at the Company](Staying-at-the-Company.md) |
| Wild | Nothing changes. A wild one still comes to the haynet once for a meal: see [Wild pegasi](Wild-Pegasi.md) ("Calling them with the haynet") |

It grazes all the time it's on the ground by itself outdoors, even if its head isn't down. It can't graze at the Company or in the ship.

## When it's hungry
- Its rider is warned when it's at 25% and 10%.
- **At 0% in the air, it glides down.** You can still steer, but you can't go up. Once it lands, you have to get off.
- You can get back on when it has at least 2%.
- **A [carrot](Item-Carrot.md)** gives it a little food anywhere.

## When it's starving, it goes to find food
**At 2% food or less, a tame pegasus that nobody is riding makes sure it eats.** It never just stands there starving.
- **On the ground outdoors,** it's already grazing, so it stays where it is.
- **Anywhere it can't graze** (in the ship, at the Company, or in a hazard), it sets off to eat:
- **If the haynet has hay,** it walks to the haynet, wherever it is, and eats.
- **Otherwise it looks for grass outdoors,** up to 60 m away. From inside the ship, it walks out of the door first. It grazes there until it has 30% food (or for about 3 minutes at most).
- **Then it goes back to its spot.**
- **At the Company there's no grass,** so without hay it waits there and tries again.

![A starving pegasus that walked out of the ship to graze beside it](https://raw.githubusercontent.com/9-7-8/LC_Pegasus/main/docs/wiki-images/starving-grazing-in-game.jpg)

## The haynet
**It's free, and it's put up the first time you buy hay for your ship.** Until then there's no haynet. After that it stays for good, saved with the ship, even if you're fired. **It hangs inside the ship, on the wall by the file cabinet**, so a pegasus in the ship can always eat. It works at the Company too.

1. **Land, then type `hay` or `buy hay` at the terminal.** It costs 50 credits, and goes straight into the net (the first time, the net is put up and filled). The store's list shows it too.
2. **A hungry pegasus goes to it by itself.** It has to be below 90% food, within 30 m of the net, and not being ridden, and the net has to be within 30 m of the spot where it's staying. **Leave it near the ship, or in it, and it eats when it needs to.** A starving one goes from anywhere.
3. **It eats in about 1 second,** and only eats as much as it needs. Then it goes back to its spot.

- **A full net can feed two empty pegasi completely** (since 0.6.15; before, one). Several can share it, or one can eat some now and more later. You can see how much is left.
- **If there's still some hay, refilling the net costs the same.** It's cheapest to wait until your pegasus is hungry.
- **It won't go** if the place where it would stand is in water or another hazard.
- **Hay left in the net stays there when the ship leaves,** and is saved with the ship (since 0.6.10). Being fired empties it.

Before 0.3.0, the haynet hung on the outside of the ship. If your ship already had one, it's inside now.

## Messages
| Message | Why you see it |
|---|---|
| "It's getting hungry (25% left)" | You're riding it, and it has 25% left |
| "It's very hungry (10% left)" | You're riding it, and it has 10% left |
| "It's too hungry to be ridden" | It's at 0%, or you tried to get on when it had less than 2% |
