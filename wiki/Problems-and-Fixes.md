# Problems and fixes

> **Spoilers:** this page explains how everything works.

## Riding
| What's wrong | What to try |
|---|---|
| There's no "Ride : [E]" prompt | Get closer (about 4.5 m) and look at its body. Nothing else you can use can be in the way, and nobody can be riding it. The ship has to be landed and not leaving. It also needs to have been out for a moment, so your game knows about it |
| "Land first" | You're too high to get off. Hold Crouch to go down |
| It won't take off | It needs more than 10% stamina. Let it rest on the ground |
| It's sinking and won't rise | It's out of stamina. It will glide down safely |
| It's slow | You're carrying a lot. See [Riding and flying](Riding-and-Flying.md) |
| It turns back by itself | It's at the edge of where it can go, or at the height limit |
| The keys aren't what you expect | Moving, Jump and Crouch use your game's own keys, and getting on and off uses Interact. The prompts always say E, even if you've changed it. The hint "Jump: take off / rise    Crouch: sink / land    E: get off" shows for 12 seconds after you get on |
| You're standing on its back, or its head goes into a wall | Known problems. See the [FAQ](FAQ.md) |

## Your jar or pegasus
| What's wrong | What to try |
|---|---|
| You can't open the jar | See the messages on [Pegasus jar](Item-Pegasus-Jar.md) |
| Your new jar is empty | `NewJarsHaveAPegasus` might be off on the host's game, or it might still be loading. Wait a few seconds |
| You can't find your pegasus | Scan. If there's no label, it isn't out. If you left it on a moon, it's gone. See [What you keep and lose](What-You-Keep-and-Lose.md) |
| A jar turned empty, and the log says "is already somewhere else, so this jar is empty" | The same pegasus was already outdoors or in another jar. There can only be one, so this jar was emptied. The pegasus isn't lost |

## Changing your mods
**Back up your save first.** It's in `%USERPROFILE%\AppData\LocalLow\ZeekerssRBLX\Lethal Company`. If you use Company R&D, copy its `CompanyRnD` folder there too.
- **Adding this mod to a save you already have:** nothing needs setting up. You'll start with no pegasi. *Not confirmed.*
- **Updating it:** everyone should update together. Until version 1.0, an update could change how pegasi are saved.
- **Removing it:** the jars won't load properly without it. Other mods' items in that save might change too. *Not confirmed, so make a backup first.*

## Log messages
These are in `BepInEx/LogOutput.log`.
| Message | What it means |
|---|---|
| "Riders won't look like they're sitting, because some of their leg bones weren't found. These were:" | That player's body model isn't built like the game's own, so they'll look like they're standing on the pegasus. Riding still works. A mod that replaces player models could cause this |
| "Couldn't load the saved pegasi" | The host couldn't read some or all of the saved details. Pegasi in jars may get new names and coats. **Stop playing and restore your backup** |
| "Couldn't save the pegasi" | Changes to your pegasi may not be in the save |
| "Couldn't read a message" | Players' versions may not match |

## Reporting a problem
[Open an issue](https://github.com/9-7-8/LC_PegasusInAJar/issues/new). Say what happened, how to make it happen again, how many players there were and your mod versions, and add your `LogOutput.log`. **Check the log for anything private first**, like your Windows username.
