# Settings

> **Spoilers:** this page explains how everything works.

They're in `BepInEx/config/nine78.pegasusinajar.cfg`. The file kept its old name from when the mod was called Pegasus in a Jar, so your settings carry over. With [LethalConfig](https://thunderstore.io/c/lethal-company/p/AinaVT/LethalConfig/) installed (from 0.1.1), they're all in its in-game menu too, with sliders and dropdowns. `IdleAnimations` works as soon as you change it; the rest need a restart.

- **The host's count for** everything in Wandering, Wild pegasi, and Food and health (except prices and `CrewCanHurtIt`), and for `FigurinesWhenLeaving` and `WhistleRange`.
- **Each player has their own** `WhistleKey`, `BagKey`, `UnloadKey`, `Volume`, `IdleAnimations` and `CrewCanHurtIt`. For the keys, use Unity's names, such as `K`, `B`, `U` or `LeftAlt`. `None` turns one off.
- **The rider's count for** their own speed, turning, flying time, rest and height. While nobody is riding, the host's count for rest and height. **Settings aren't shared between players yet**, so it's best if everyone's match.
- **For the prices of saddlebags, carrots and hay,** everyone's should match.
- **Old settings:** 0.3.0 took the jar out, so it deletes the old `Jar` settings (`Price`, `NewJarsHaveAPegasus`, `PutAwayWhenLeaving`) and `WaitAtJar` from the file the first time it starts. See [Old jars](Old-Jars.md).
## Tame pegasi
| Setting | Default | What it does |
|---|---|---|
| `FigurinesWhenLeaving` | true | When the ship takes off, every tame pegasus that isn't on board becomes a little figurine on the ship's floor, and wakes up again once the ship has landed. One inside the ship always does, with this on or off. With it off, any left outdoors are left behind for good. At the Company with Company R&D installed, one left outdoors stays there instead, and is fed while you're away. |
| `WhistleKey` | K | The key that whistles for your tame pegasi: every one that can hear you comes to you, and then stays there. Only outdoors or in the ship, not inside the facility. Each player can choose their own. |
| `FlyBackKey` | H | While riding outdoors: the pegasus flies you back to the ship on its own, glides in through the door and walks to beside the lever. Press a move, rise or sink key (or this key again) to take the reins back. Each player can choose their own. None: no key. |
| `WhistleRange` | 150 | How far away a tame pegasus can hear your whistle (m). |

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
| `DiveAcceleration` | 4 | How fast it picks up speed diving (m/s each second), going straight down; less the shallower the dive. There's no top speed going down. Swift wings make it more. 0 = diving doesn't speed it up. Each rider's own setting applies to their ride. |
| `ClimbDeceleration` | 4 | How fast it loses speed climbing (m/s each second), going straight up; less the shallower the climb. It never goes slower than the rider's walking speed. 0 = climbing doesn't slow it. |
| `LevelFlightEase` | 2 | How fast it goes back to its normal speed in level flight or hovering, after a dive or a climb (m/s each second). The fly-by-itself flights (H, J) always go at the normal speed. |
| `FlyingSeconds` | 90 | How long it can stay in the air, including hovering. When it runs out, it glides down. |
| `RestSeconds` | 30 | How long it takes to get all its stamina back on the ground. |
| `MaxHeight` | 60 | How far above the highest outdoor monster point on the moon it can fly (m). |

## Saddlebags
| Setting | Default | What it does |
|---|---|---|
| `SaddlebagPrice` | 60 | What a saddlebag costs in the store. Restart the game after changing it. |
| `BagKey` | B | The key that puts what you're holding in a saddlebag. With empty hands, it takes the last item out. Each player can choose their own. |
| `UnloadKey` | U | The key that unloads every saddlebag into the ship, when the pegasus is close to it. Each player can choose their own. |

## Company R&D
| Setting | Default | What it does |
|---|---|---|
| `TamingUnlockedBy` | TamingUnlock.Free | With Company R&D installed: CompanyRnD = nobody can tame a wild pegasus (ride it or feed it a carrot) until the crew has researched Pegasus taming; Free = anyone can tame from the start. Without Company R&D it's always free. The host's setting applies to everyone. |
| `SaddlebagSoldBy` | PegasusMod.BagSale.Store | With Company R&D installed: CompanyRnD = saddlebags are a research project (after Pegasus taming), then each player buys them in CRD STORE and the game's store doesn't sell them; Store = the game's store sells them. Without Company R&D they're always in the store. The host's setting applies to everyone. |

## Food and health
| Setting | Default | What it does |
|---|---|---|
| `RidingHunger` | 12 | How much of its food it uses each minute while it's being ridden with no weight (%). It's twice as much at 200 lb, and keeps going up after that. |
| `IdleHunger` | 2 | How much of its food it uses each minute when nobody is riding it and it can't graze: in the air, or at the Company (%). |
| `GrazingPerTrip` | 50 | How much food it would get from grazing for a whole trip, after its normal hunger (%). It grazes when nobody is riding it and it's on the ground, but never at the Company. |
| `HayPrice` | 50 | What it costs to fill the haynet. A full net can feed two empty pegasi completely, or be shared. |
| `CarrotPrice` | 30 | What a carrot costs in the store. Restart the game after changing it. |
| `CarrotFood` | 10 | How much food a carrot gives a tame pegasus (%). It tames a wild one instead. |
| `HealingPerMinute` | 5 | How much health it gets back each minute when it's more than half full (%). |
| `LightningDamage` | 80 | How much health lightning takes when it strikes the pegasus (%). Anyone close by is hurt or killed by it as usual. |
| `CrewCanHurtIt` | false | Hits from other players on its rider hurt it too. |

## Wild pegasi
| Setting | Default | What it does |
|---|---|---|
| `OnSafeMoons` | 1 | How many wild pegasi wait on a moon with risk level D, C, B or A, every time you land (never at the Company). Moons with a risk level of their own count as these. |
| `OnRiskyMoons` | 2 | How many wait on a moon with risk level S or S+. |
| `OnRiskiestMoons` | 3 | How many wait on a moon with risk level S++ or S+++. |
| `MoonCounts` | (empty) | Your own numbers for some moons, which replace the ones above. For example: Experimentation:2, March:0 |
| `TameChance` | 25 | The chance that jumping on a wild one tames it the first time (%). |
| `TameChanceAfterEachThrow` | 15 | How much that chance goes up each time it throws someone off (%). Jumping off early doesn't change it. |
| `ThrowHeightAtLeast` | 18 | The lowest it climbs before it throws its rider off (m). The fall always hurts, from any height, but only ThrowDeathChance decides whether it kills. |
| `ThrowHeightAtMost` | 34 | The highest it climbs before it throws its rider off (m). |
| `HaynetCallsWildOnes` | true | While the ship is landed and the haynet has hay, wild pegasi anywhere outdoors on the moon come to it once for a meal (an eighth of a full net). The meal counts as one more try for taming (TameChanceAfterEachThrow), and afterwards it stays near the ship. |
| `ThrowDeathChance` | 10 | The chance that being thrown off kills the rider (%). The host rolls it once for each throw, so it's the same for everyone. Otherwise the landing hurts like a bad fall (30 to 80 health), but always leaves them alive. 0 = a throw never kills, 100 = it always does. |

## Sounds
| Setting | Default | What it does |
|---|---|---|
| `Volume` | 0.6 | How loud its sounds are. 0 turns them off. Each player can choose their own, and monsters can't hear them. |

## Looks
| Setting | Default | What it does |
|---|---|---|
| `IdleAnimations` | true | While it stands still with nobody on it, it holds its head up and looks around, flicks its ears and tail, breathes, rests a hind leg, and now and then grazes, shakes its head or settles its wings. Off = it just stands. Each player can choose their own; the occasional moves are timed the same way on every game, so everyone who has it on sees the same ones. |

## Wandering
| Setting | Default | What it does |
|---|---|---|
| `Distance` | 40 | How far a wild pegasus wanders from where it was found, in any direction (m). Tame ones don't wander: they stay where you got off. |
| `ReturnAfterAtLeast` | 60 | The shortest time before a wild pegasus goes back to where it was found (seconds). |
| `ReturnAfterAtMost` | 180 | The longest time before a wild pegasus goes back to where it was found (seconds). |
