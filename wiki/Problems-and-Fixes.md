# Problems and fixes

> **Spoilers:** this page explains how everything works.

## Riding
| What's wrong | What to try |
|---|---|
| There's no "Ride : [E]" prompt | Get closer (about 4.5 m) and look at its body. Nothing else you can use can be in the way, and nobody can be riding it. The ship has to be landed and not leaving. It also needs to have been out for a moment, so your game knows about it. It can't be ridden while it's too hungry, dying or dead. For a wild one, the prompt is "Jump on : [E]", and it doesn't show for 15 seconds after someone comes off |
| "Land first" | You're too high to get off. Hold Crouch to go down |
| It won't take off | It needs more than 10% stamina. Let it rest on the ground |
| It's sinking and won't rise | It's out of stamina or food, or it's dying. It will glide down safely |
| It won't let you ride | It needs at least 2% food. See [Food and the haynet](Food-and-Haynet.md) |
| It won't turn round | There isn't room. Push the other way to back out |
| It's slow | You and its saddlebags are carrying a lot. See [Riding and flying](Riding-and-Flying.md) |
| It turns back by itself | It's at the edge of where it can go, or at the height limit |
| The keys aren't what you expect | Moving, Jump and Crouch use your game's own keys, and getting on and off uses Interact. The control tips at the top right show your own keys the whole time you ride. Looking at a pegasus shows "Ride : [E]" with your Interact key |
| Its wings or tail go into a wall | They don't stop at walls, but the rest of its body does |
| A bag key does nothing | Look straight at the pegasus from close by, or ride it. Another mod may use the same key, so try changing `BagKey` or `UnloadKey` |
| There's no haynet | It only appears once you've bought hay for your ship (type `hay` at the terminal). After that it stays for good |
| It won't go to the haynet | It only goes if it's below 90% food, nobody is riding it, and it's within 30 m. The net also has to be within 30 m of the spot where it's staying. A starving one goes from anywhere |
| It doesn't come when you whistle | Whistle outdoors or in the ship, after landing. It has to be within 150 m, tame, and not ridden. From inside the facility you see "Your pegasus can't hear you in here". Another mod may use K too, so try changing `WhistleKey` |

## Your pegasus
| What's wrong | What to try |
|---|---|
| Your jar is gone | The jar was taken out in 0.3.0. It was paid back, and a full one became a figurine. See [Old jars](Old-Jars.md) |
| It left its spot | It was starving and went to find food, and comes back once it's eaten. Or its spot was in a hazard, so it moved to the nearest safe place |
| It went somewhere players can't reach (past a cave's walls, above its roof, into rock) | It shouldn't any more: it never picks somewhere players can't reach to go to, and if it ends up there anyway with nobody riding it, it's put back at its spot (or the nearest open outdoor spot) after 15 seconds |
| You can't find your pegasus | Scan outdoors or in the ship, or whistle (K). If there's no label, it isn't out: look for its figurine in the ship. See [What you keep and lose](What-You-Keep-and-Lose.md) |
| A figurine vanished, and the log says "is already somewhere else, so its figurine goes" | The same pegasus was already outdoors, or another figurine. There can only be one, so this figurine went. The pegasus isn't lost |

## Changing your mods
**Back up your save first.** It's in `%USERPROFILE%\AppData\LocalLow\ZeekerssRBLX\Lethal Company`. If you use Company R&D, copy its `CompanyRnD` folder there too.
- **Adding this mod to a save you already have:** nothing needs setting up. You'll start with no pegasi. *Not confirmed.*
- **Updating it:** everyone should update together. Until version 1.0, an update could change how pegasi are saved.
- **Updating from 0.2.0 or older:** old jars are paid back, and full ones become figurines. See [Old jars](Old-Jars.md).
- **Removing it:** figurines won't load properly without it. Other mods' items in that save might change too. *Not confirmed, so make a backup first.*

## Log messages
These are in `BepInEx/LogOutput.log`.
| Message | What it means |
|---|---|
| "Riders won't look like they're sitting, because some of their leg bones weren't found. These were:" | That player's body model isn't built like the game's own, so they'll look like they're standing on the pegasus. Riding still works. A mod that replaces player models could cause this |
| "Riders' bodies will face where they're looking, because this player's hips can't be turned by themselves" | That player's body model isn't built like the game's own, so their whole body turns to where they're looking. They can look like they're riding backwards. Riding still works. A mod that replaces player models could cause this |
| "Couldn't load the saved pegasi" | The host couldn't read some or all of the saved details. Pegasi that are figurines may get new names and coats. **Stop playing and restore your backup** |
| "Couldn't save the pegasi" | Changes to your pegasi may not be in the save |
| "Couldn't load the haynet" or "Couldn't save the haynet" | The haynet may be missing, or lose its hay, until hay is bought again. Nothing else is lost |
| "Couldn't give Pegasus its Store Sections section" | With Store Sections installed, Pegasus's goods may show in the store's general list instead of their own section. They can still be bought |
| "Fly back: no shipDoorNode, lever or shipInnerRoomBounds" | A mod has changed the ship so the fly-back key can't find its door or lever. Fly back by hand |
| "There's nowhere in the ship to unload the saddlebags" | The mod couldn't find a clear place on the ship's floor, so nothing was unloaded. Move some items, or take them out of the bags with the other key. A mod that changes the ship could cause this |
| "Couldn't read a message" | Players' versions may not match |
| "Company R&D isn't installed, so taming is free and saddlebags are sold in the store. Set [Company R&D] TamingUnlockedBy to Free and SaddlebagSoldBy to Store to stop this message." | The two Company R&D settings are on, but Company R&D isn't there, so they do nothing |
| "Couldn't add taming and saddlebags to Company R&D's research (taming is free, saddlebags are in the store)" | Company R&D is installed but didn't accept the projects (maybe a very old version) |
| "Couldn't take saddlebags off the game's store" | Saddlebags come from Company R&D, but the game's store may still sell them too |
| "Couldn't use Company R&D's storage API, so pegasi left at the Company follow a copy of its rules" | Company R&D 0.18.0 or newer is installed but its storage API didn't answer as expected. Pegasi left at the Company still stay there, using the rules from before 0.6.2 |
| "A Pegasus API hook failed" or "A WildCount hook failed" | Another mod that builds on Pegasus had an error when it was told something. Pegasus carries on; that mod may not do its part. Report it to that mod |
| "Couldn't build tack" | Another mod's tack couldn't be made, so it isn't shown. Riding still works. Report it to the mod that adds that tack |
| "Couldn't take the old jar out of the store" | The old jar may show in the store. Don't buy it: it's paid back and taken away as soon as it arrives. LethalLib may have changed |

## Reporting a problem
[Open an issue](https://github.com/9-7-8/LC_Pegasus/issues/new). Say what happened, how to make it happen again, how many players there were and your mod versions, and add your `LogOutput.log`. **Check the log for anything private first**, like your Windows username.

## Warnings about LethalConfig or Coroner
These only appear if one of those mods is installed but has changed in a way this version doesn't expect. The pegasus works the same either way.

- `Couldn't add the settings to LethalConfig: ...`: the settings aren't in LethalConfig's menu. They still work from the settings file.
- `Couldn't set up Coroner's death lines: ...` or `Couldn't tell Coroner how a player died: ...`: the report shows Coroner's usual line instead of a pegasus one.
- `Coroner already has a death line with this name (another copy of this mod?), so its deaths won't get ours: ...`: another mod (or a second copy of this one) already uses that line's name, so those deaths show its line instead.
