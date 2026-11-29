# Settings

> **Spoilers:** this page explains how everything works.

They're in `BepInEx/config/nine78.pegasusinajar.cfg`.

- **The host's count for** everything in Wandering, and for `NewJarsHaveAPegasus` and `PutAwayWhenLeaving`.
- **The rider's count for** their own speed, turning, flying time, rest and height. While nobody is riding, the host's count for rest and height. **Settings aren't shared between players yet**, so it's best if everyone's match.
- **For the jar's price,** everyone's should match.

## Jar
| Setting | Default | What it does |
|---|---|---|
| `Price` | 120 | What a jar costs in the store. Restart the game after changing it. |
| `NewJarsHaveAPegasus` | true | New jars come with a tame pegasus inside. This is for testing, until there are wild ones to find. |
| `PutAwayWhenLeaving` | false | When the ship leaves, pegasi that are still outdoors go into empty jars in the ship, one in each. Any without a jar are left behind. It doesn't do anything at the Company if Company R&D is installed, because they stay there. |

## Riding
| Setting | Default | What it does |
|---|---|---|
| `Speed` | 1 | How fast it goes, compared with a running player who isn't carrying anything. It's the same on the ground and in the air. |
| `WeightEffect` | 0.25 | How much weight slows it, compared with how much it slows a player. 0.25 = a quarter as much, so 105 lb leaves it at 80% speed. |
| `SecondsToFullSpeed` | 1.5 | How long it takes to reach full speed. |
| `SecondsToStopOnGround` | 1.5 | How long it takes to stop from full speed on the ground. |
| `SecondsToStopInAir` | 3.5 | How long it takes to stop from full speed in the air, before it hovers. |
| `TurnOnGround` | 120 | How fast it turns on the ground, in degrees a second. |
| `TurnInAir` | 75 | How fast it turns in the air, in degrees a second. |
| `ClimbSpeed` | 0.6 | How fast it rises and sinks, compared with how fast it goes forwards. |
| `FlyingSeconds` | 90 | How long it can stay in the air, including hovering. When it runs out, it glides down. |
| `RestSeconds` | 30 | How long it takes to get all its stamina back on the ground. |
| `MaxHeight` | 60 | How far above the highest outdoor monster point on the moon it can fly (m). |

## Wandering
| Setting | Default | What it does |
|---|---|---|
| `Distance` | 40 | How far it goes from its jar when nobody is riding it, in any direction (m). |
| `ReturnAfterAtLeast` | 60 | The shortest time before it goes back to its jar (seconds). |
| `ReturnAfterAtMost` | 180 | The longest time before it goes back to its jar (seconds). |
| `WaitAtJar` | 10 | How long it stays by its jar each time it's back (seconds). |
