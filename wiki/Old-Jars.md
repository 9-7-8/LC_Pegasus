# Old jars

> **Spoilers:** this page explains how everything works.

**Up to 0.2.0, this mod was called Pegasus in a Jar,** and you kept your pegasus in a jar you bought at the store. **In 0.3.0 the jar is gone.** A tame pegasus now stays where you get off it, comes when you [whistle](Wandering-and-Scanning.md), and becomes a [figurine](Item-Pegasus-Figurine.md) in the ship when you leave.

**Your old saves and settings still work.** Here's what happens to the jars in them.

## Jars in an old save
The host's game does this a moment after each old jar loads:

1. **The jar is paid back.** The crew gets back what a jar cost: 120 credits, or the price the host had set for jars in the old settings.
2. **A full jar becomes a figurine** of the pegasus that was inside it, where the jar stood. It has the same name, coat, saddlebags, food and health. Once the ship has landed, it wakes up as your pegasus. See [Pegasus figurine](Item-Pegasus-Figurine.md).
3. **The jar is taken away.** Empty jars are just paid back.

<!-- picture: 43-migrated (an old jar's pegasus as a figurine where the jar stood) -->

There's only ever one of each pegasus. If the pegasus from a jar is already somewhere else (outdoors, or as a figurine), the jar is only paid back.

The jar can't be bought any more. It's taken out of the store, so it doesn't show in the list.

## Old settings
The jar's settings did nothing after 0.3.0, so they're deleted from the settings file the first time the new version starts: `Price`, `NewJarsHaveAPegasus`, `PutAwayWhenLeaving` and `WaitAtJar`. The old jar price is read first, for the refunds. Every other setting keeps its value. See [Settings](Settings.md).

## What replaced the jar
| Before (with a jar) | Now |
|---|---|
| Open the jar to let it out | It's always out. Get off, and it stays there |
| It wandered around its jar | A tame one stays where you got off. Only wild ones wander |
| Put it back in the jar to take it home | When the ship takes off, it becomes a figurine on the ship's floor (`FigurinesWhenLeaving`, on by default) |
| `PutAwayWhenLeaving` put it in an empty jar | `FigurinesWhenLeaving` needs no jar at all |
| Carry the jar to move it somewhere | Ride it there, or [whistle](Wandering-and-Scanning.md) and it comes to you |

This page was written from the code. Loading a real old save with jars in it, with other mods' items, is *Not confirmed* yet. **Back up your save before you update,** as with any mod update.
