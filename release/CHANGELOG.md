# Changelog

## 0.6.26
- Code clean-up; no change in behaviour.

## 0.6.25
- **A little less memory.** The wing picture no longer keeps a second copy in the PC's memory (about 4 MB), and the table that coats are painted from (about 3.4 MB) is let go once the coats are painted, and worked out again when a new coat needs it. Nothing looks or plays differently.

## 0.6.24
- **Take-off puts the saddlebags in the ship inventory too.** With ShipInventoryUpdated installed and its chute on the ship, a pegasus's bags are emptied into the ship inventory as the ship takes off, the same way U does it (0.6.22 only did it for U; take-off still put everything on the ship's floor). Anything its chute wouldn't take, and anything that goes wrong, stays on the ship's floor, so nothing is lost. Without ShipInventoryUpdated, nothing changes.

## 0.6.23
- **Diving picks up speed, climbing loses it.** In the air, sinking (Shift) while flying makes the pegasus faster and faster, with no top speed going down; rising (Space) slows it, never below the rider's walking speed; level flight and hovering ease it back to its normal speed. The steeper the dive or climb, the bigger the change. Swift wings still matter: they raise the normal speed and make dives speed up faster. New rider settings in `[Riding]`: `DiveAcceleration` (4 m/s each second, straight down), `ClimbDeceleration` (4, straight up) and `LevelFlightEase` (2); also in LethalConfig.
- The fly-by-itself flights (H, J) ignore it: they always fly at the normal speed, and any speed from a dive fades within about a second when one starts. Landing out of a fast dive skids down to a gallop the same way. Hitting something takes away the speed it stops.
- Fast dives can't pass through the ground: it moves at most 1 m between checks, and lands wherever it meets ground on the way. There's still no fall damage for the pegasus or its rider.
- Other players see a fast pegasus where it is: their game carries it on at its last speed instead of trailing behind it, and only jumps it on a big gap.

## 0.6.22
- **With Company R&D, Ship homing and Main door homing are research**, like the pegasus upgrades: two projects (Pegasus ship homing, Pegasus main door homing), one level each, paid in scrap at the bench, and the store doesn't sell them. `FlyBackToShip` and `FlyToMainEntrance` have a new choice, CompanyRnD, and it's the new default (StorePurchase, On and Off are still there). Without Company R&D, CompanyRnD means StorePurchase ($200 each in the store, as before), with one warning in the log. A homing already bought still works. Settings files made by an older version keep the value they have.
- **U is now "Put in ship".** With [ShipInventoryUpdated](https://thunderstore.io/c/lethal-company/p/LethalCompanyModding/ShipInventoryUpdated/) installed and its chute on the ship, U puts what's in the saddlebags straight into the ship inventory, for everyone. Anything its chute wouldn't take (its blacklist, a full inventory), and anything that goes wrong, goes onto the ship's floor as before, so nothing is lost. Without it, U works as before.

## 0.6.21
- **With Company R&D, the three pegasus upgrades can be researched forever**, like Company R&D's other number upgrades: each level costs more scrap than the last (Company R&D's shared cost curve, `[Balance] CostCurveBase`), and each makes it better, by a little less each time, up to a limit so nothing breaks:
  - **Swift wings:** 1.25x speed in the air at level 1, 1.46x at 2, 1.63x at 3, 1.90x at 5, 2.26x at 10, never past 2.5x.
  - **Strong back:** food use 68% at level 1, 49% at 2, 37% at 3, 26% at 5, never below 20%. Weight slows it half as much at level 1, a quarter at 2, an eighth at 3, and so on.
  - **Hardy heart:** health 1.5x at level 1, 1.97x at 2, 2.42x at 3, 3.24x at 5, 4.92x at 10, never past 10x.
- Without Company R&D the store versions are still bought once (level 1): Company R&D's own number upgrades have no store version either.
- With a Company R&D older than its levels API, they're one level, as in 0.6.20.

## 0.6.20
- **New: three pegasus upgrades** for every tame pegasus on the ship, one step each:
  - **Swift wings:** flies 25% faster in the air (walking is the same).
  - **Strong back:** eats a third less, riding or not, and what it and its rider carry slows it half as much.
  - **Hardy heart:** 50% more health: every hit, fall or lightning strike takes a third less.
- **With Company R&D, they're research:** each is its own project (Pegasus swift wings, Pegasus strong back, Pegasus hardy heart), paid in scrap at the bench like Company R&D's other projects, and the store doesn't sell them. How much scrap they need is Company R&D's own setting.
- **Without Company R&D, they're store purchases** in the Pegasus section, after the homing lines: type `swift wings` ($300), `strong back` ($250) or `hardy heart` ($350) at the terminal, with or without `buy`. Once bought, they work for the whole crew, are saved with the ship, and are lost when the crew is fired. Without Company R&D, one warning in the log says so.
- New host settings: `[Company R&D] UpgradesFrom` (CompanyRnD by default, or Store to sell them for credits even with Company R&D; restart after changing it), and `[Upgrades] SwiftWingsPrice`, `StrongBackPrice`, `HardyHeartPrice` (also in LethalConfig, and changes reach everyone at once).

## 0.6.19
- **New: fly to the main entrance.** While riding outdoors, press J (`FlyToMainEntranceKey`) and your pegasus flies you to the facility's main entrance by itself and lands on the ground just in front of the door. Any movement key, Jump, Sprint or J again takes the reins back; H switches to flying back to the ship (and J during a fly back switches the other way). At the Company, which has no entrance, it just says so.
- **Both flights are now store purchases by default**, in the store's Pegasus section next to hay and saddlebags: type `ship homing` (fly back to the ship, H) or `main door homing` (fly to the main entrance, J) at the terminal, $200 each. Once bought, it works for the whole crew, is saved with the ship, and is lost when the crew is fired. New host settings `FlyBackToShip` and `FlyToMainEntrance` (StorePurchase, On or Off; also in LethalConfig, and changes reach everyone at once), with `FlyBackToShipPrice` and `FlyToMainEntrancePrice`. Set them to On for the old behaviour (fly back free from the start).
- **Sink with Sprint (Shift) instead of Crouch (Ctrl).** It follows your own Sprint key if you've changed it. Sprinting does nothing else while riding, and Crouch now does nothing while riding. With the game's toggle sprint on, getting off never leaves you sprinting.
- The ride tips show the flight keys on one line ("Fly to ship [H] / main door [J]") when both work, so the saddlebag keys keep their room.

## 0.6.18
- Riders duck everywhere, not only at the ship: under branches, rock arches, overhangs and cave ceilings too, on the ground or in the air, by as much as is needed plus 10 cm, and sit up again once there's room. A gap lower than the pegasus itself still stops it, as before.

## 0.6.17
- Riders duck at the ship. Sitting up, a rider's head is about a metre above the pegasus's own and hit the top of the door frame, so flying back (H) still stopped at the doorway. Now, near the ship, the rider leans forwards along its neck and sinks onto its back whenever something low is above or just ahead (measured from the ship itself), by as much as is needed plus 10 cm, and sits up again once there's room. Their view goes down with them, and everyone sees them duck. It works riding in by hand too. The hop through the doorway is still there if anything else stops it.

## 0.6.16
- Flying back to the ship (H) finishes the trip. In 0.6.14 it could circle in front of the door without ever lining up, or stop with its head against the door frame. Now it settles in front of the door wherever it ends up close enough (and moves on after a few seconds whatever happens), glides in lower, at the height its head has when it walks in, and if the door frame still stops it, it hops the last step onto the ship's floor and walks in.

## 0.6.15
- Twice the hay for the same price: a purchase now fills the haynet with enough to feed two empty pegasi completely (before, one). Hay already in a net keeps its amount, and the net shows how full it is out of the new, bigger fill. A wild pegasus's one meal is the same amount as before (now an eighth of a full net).

## 0.6.14
- Flying back to the ship (H) now works where the ship stands above a slope. Before, it landed on the ground outside the door and tried to walk up into it, which can't work when the ground is below the ship's floor, and it could brush the ship's hull. Now it never lands outside: it stays above the ship's roof near the ship, comes down to a point in front of the door at the height of the ship's floor, glides in through the doorway, settles on the floor and walks to beside the lever. If it's too tired to fly, it waits ("Your pegasus is catching its breath") instead of giving up.

## 0.6.13
- New coats: pure black and pure white. Each new pegasus (from a jar or in the wild) has a 3% chance of each: one colour all over, mane, tail and wings included, with no markings. Every pegasus you already have keeps its coat.

## 0.6.12
- New: fly back to the ship. While riding outdoors, press H (`FlyBackKey`) and your pegasus flies you home by itself: up over the ground, across to the ship's door, down, and in to beside the lever. Any movement key, Jump, Crouch or H again takes the reins back.
- Getting off while holding an item no longer leaves the saddlebag key tips ("Put in saddlebag") in the control tips at the top right.
- Big updates reach the other players: when the ship took off with full saddlebags, the message about everything unloaded into the ship was too large to send (an error in the log), so other players didn't hear about it. Large messages are now sent in pieces.
- An error while unloading saddlebags at take-off can no longer cost you pegasi. That error stopped the take-off step part-way, and every tame pegasus not yet turned into a figurine was treated as left behind and lost. Now each one still becomes a figurine, and the error is logged.

## 0.6.11
- Loads faster in big packs. Looking up other mods' types no longer searches every type of every loaded mod each time.

## 0.6.10
- Hay in the haynet now stays there when the ship leaves, and is saved with the ship. Being fired empties it. Hay can now also be bought in orbit.

## 0.6.9
- On the ground, the back key now makes your pegasus walk backwards instead of turning round. Looking behind you and pressing back still walks it the way it already faces, and in the air nothing changes.

## 0.6.8
- With Coroner 2.4.2 (and other versions), deaths a pegasus causes get their own line on the performance report again. Before, the call to Coroner didn't match 2.4.2 and only logged a warning.

## 0.6.7
- With Store Sections, the old Pegasus jar and the figurine are no longer given the PEGASUS section (neither is sold; the jar never showed on the store page). The debug self-test also checks that "buy pegasus jar" can't buy it.

## 0.6.6
- With Store Sections, the Pegasus jar (and the figurine, if a store lists it) is in the PEGASUS section too; the jar was in OTHER.

## 0.6.5
- With Store Sections, the PEGASUS section now always comes right after FUN and before Silver Bars' section (it had the same place number as Silver Bars, so their order depended on load order).

## 0.6.4
- With Store Sections (0.2.0 or later) installed, everything Pegasus sells (the saddlebag, carrots and hay) is in its own PEGASUS section of the terminal store, after the usual ones. Without it nothing changes.

## 0.6.3
- **Idle moves: a pegasus standing still with nobody on it no longer just stands there with its head down.** It holds its head up and looks around now and then, flicks its ears and tail, breathes, rests one hind leg and then the other, and every so often has a short graze (6 to 10 seconds; more often when it's hungry, never in the ship or at the Company), shakes its head, or lifts and shivers its wings and folds them again. Before, it put its head down to graze after 3 seconds and kept it there.
- The moves fade out in a quarter of a second when someone gets on or it starts to move, so they don't touch riding. Looking around, head shakes, resting a leg, grazing and the wings are timed from the game's shared clock, so everyone sees the same ones at about the same time, with nothing extra sent; breathing and the ear and tail flicks are each player's own.
- New setting `Looks / IdleAnimations` (on by default), each player's own; it takes effect at once, also from LethalConfig. Grazing still feeds it the same as before, whether its head is down or not.
- The numbers are a first guess, to be tuned once they've been seen in the game.

## 0.6.2
- **With Company R&D 0.18.0 or newer, pegasi left at the Company follow Company R&D's own storage**: they're put back as soon as Company R&D has put its items back (no more fixed 3.5 s wait), and getting fired follows its "keep what's stored at the Company" setting through its API. With an older Company R&D nothing changes.

## 0.6.1
- **Change: Pegasus is no longer locked behind Company R&D by default.** `TamingUnlockedBy` now defaults to Free and `SaddlebagSoldBy` to Store, so anyone can tame a wild pegasus from the start and saddlebags are in the game's store, with or without Company R&D. The research is still there for crews who want it: set either to CompanyRnD. If you ran 0.6.0, your settings file still says CompanyRnD; change it to Free and Store (or delete those two lines) to get the new defaults.

## 0.6.0
- **New with Company R&D: taming and saddlebags are research.** With Company R&D installed, nobody can tame a wild pegasus (ride it or win it over with a carrot) until the crew has researched Pegasus taming, and saddlebags are a research project (after taming) that each player then buys in CRD STORE; the game's store stops selling them. Settings in `[Company R&D]`: `TamingUnlockedBy` (CompanyRnD or Free) and `SaddlebagSoldBy` (CompanyRnD or Store). Without Company R&D nothing changes (one note in the log).

## 0.5.0
- **New: a haynet with hay calls wild pegasi.** While the ship is landed, every wild pegasus on the moon comes to the haynet once and eats a quarter of a net. The meal makes it easier to tame (it counts as one more try: +15%), and afterwards it waits just outside the ship's door instead of far away. Setting `HaynetCallsWildOnes` (on).

## 0.4.0
- **New: a public API for other mods** (`PegasusMod.Api`): hand-made coats (wild ones can have them too), tack that hangs on the back, neck, head, chest or rump and can change speed and flying time, more names, spawning and taming wild pegasi, feeding and healing, a hook for how many wild ones wait on each moon, and events for taming, riding and dying. Pegasus itself adds no coats or tack through it: it's for other mods. See the GitHub README.
- **Change: wild pegasi wait on every moon.** Instead of a small daily chance of one, every landing (except at the Company) has 1 wild pegasus on moons of risk D to A, 2 on S and S+, and 3 on S++ and S+++, spread apart. New settings `OnSafeMoons`, `OnRiskyMoons`, `OnRiskiestMoons` and `MoonCounts` (numbers per moon) replace `ChanceOnSafestMoons`, `ChanceOnRiskiestMoons` and `MoonChances`, which are taken out of the settings file.

## 0.3.1

- **Fixed (multiplayer):** saddlebags, carrots and figurines now leave parenting to each player's game, like the game's own items. Before, another player picking one up could log "Only the server can reparent NetworkObjects".

## 0.3.0

**Pegasus in a Jar is now just Pegasus: the jar is gone.** Your saves and settings carry over.

- **Changed: a tame pegasus stays where you get off it.** No jar to carry or open: it waits right there (on the ground below, if you got off in the air) and doesn't wander off. Wild ones still roam.
- **New: whistle for it.** Press K (setting `WhistleKey`, each player picks their own) outdoors or in the ship, and every tame pegasus within 150 m that nobody is riding comes to you and then stays there. Everyone nearby hears the whistle. It can't hear you from inside the facility.
- **New: every tame pegasus comes with you when you leave** (setting `FigurinesWhenLeaving`, on by default). As the ship takes off, each tame pegasus still outdoors becomes a little figurine on the ship's floor, and wakes up again once you've landed. Turn it off and any left outdoors are left behind for good, as before.
- **New: one left at the Company is fed while you're away** (with Company R&D, which keeps things at the Company). It's still there when you come back, at full food.
- **Changed: the haynet is inside the ship**, by the file cabinet, so a pegasus in the ship can always eat. Buying `hay` fills it at once.
- **Changed: a starving pegasus goes to find food.** At 0% it walks to the haynet if there's hay, otherwise out of the ship to graze, then comes back to where it was. It never just stands there starving.
- **Fixed: coming off a pegasus high up could kill you.** Being taken off in the air (by a monster, the ship leaving, anything but a wild one's throw) now hurts like a bad fall but always leaves you alive. A failed taming throw still has its 10% chance to kill (`ThrowDeathChance`).
- **Fixed: the scan showed your pegasus through the walls from inside the facility.** Its marker now only shows when you scan outdoors or in the ship.
- **Fixed: a pegasus could get stuck outside the map** on moons with caves (like Crystallum). It only goes where players can reach, and one that still ends up outside the map is put back within 15 seconds.
- **Old jars are paid back.** Each jar in an old save gives back what it cost (120 credits unless you changed the price), and a full one becomes a figurine of its pegasus where it stood. The jar's old settings are taken out of the settings file.

## 0.2.0

- **New: ride it into the ship and take it with you.** In the ship, a pegasus stops wandering, so it never walks back out on its own. You can still ride it. When the ship takes off with a tame pegasus inside, it becomes a little figurine of itself on the ship's floor (same coat and saddlebags; anything in the bags is unloaded into the ship first). Once the ship has landed and stopped moving, it's itself again. No jar needed. The figurine can be picked up and carried like any item, and it wakes once it's lying on the ship's floor or open ground (one put in the cupboard wakes on the floor in front of it). It's saved with the ship, kept if the whole crew dies, and lost if you're fired. The jar is still the easier way to carry a pegasus around.
- **Changed: being thrown off doesn't always kill you.** A failed taming still climbs high enough to hurt, but only 10% of throws are deadly (new setting `ThrowDeathChance`). Otherwise the landing takes 30 to 80 health and always leaves you alive. The host rolls it once per throw, so every player sees the same result.
- **Changed: `PutAwayWhenLeaving` is on by default.** Pegasi still outdoors when the ship leaves go into empty jars on the ship. A settings file from an older version keeps the value it already has.
- **Changed: the pegasus's on-screen text now looks like the rest of Lethal Company.** The stamina bar, food and health line, messages and scan markers use the game's own terminal font and orange, instead of a plain default font.
- **Changed: the haynet only appears once you've bought hay.** Until the first hay is bought for your ship, there's no net on the outside of the ship. After that it stays for good, saved with the ship, even if the crew is fired.
- **Changed: the riding keys are always on screen.** For the whole ride, the game's own control tips (top right) show "Take off / rise", "Sink / land" and "Get off", plus the saddlebag keys, with your own keys if you've changed them (or your controller's buttons). Before, a hint showed for only 12 seconds after getting on. The "Ride" and "Jump on" prompts show your own Interact key too.
- **Fixed: the saddlebag tips could show a key's code name.** With the bag key changed to a number key, the tip read "[Digit3]"; it now reads "[3]", the way the game writes keys.
- **Fixed: a wild pegasus seemed to disappear after a failed taming ride.** It now flies straight back to where the ride began, lands there and stays around that spot.
- **Fixed: putting pegasi away when leaving picked the wrong ones first.** With fewer empty jars than pegasi outdoors, the nearest ones are meant to go in first, but distances were measured from the ship already up in the sky. They're now measured from where the ship stood.
- **Fixed: items stuck inside a jar from the drop ship.** The drop ship drops everything from only four spots, so a jar could land right on another item, which then couldn't be picked up. A jar that lands on another item now moves a little to the side.

## 0.1.3

- **Fixed: a Coroner error on every pegasus death.** With Coroner installed, each death a pegasus caused (thrown off while taming, falling off, lightning) made Coroner log "Tried to register duplicate Cause of Death key" as an error. The line on the performance report was already right; now there's no error. Nothing changes without Coroner.

## 0.1.2

- Test code is no longer included in the release build. No changes to how the mod plays.

## 0.1.1

- **New: LethalConfig support.** With LethalConfig installed, every setting shows in its in-game menu with the right control (sliders, dropdowns, checkboxes) and its description. Nothing changes without it, and no setting was renamed, so your settings file keeps working.
- **New: Coroner support.** With Coroner installed, deaths a pegasus causes get their own lines on the performance report: thrown off while taming one, falling off a tame one, and lightning that strikes it. Nothing changes without Coroner.

## 0.1.0

First release, made for Lethal Company v81:

- A pegasus you keep in a jar, and ride and fly outdoors
- Wild pegasi to tame with a carrot, or by jumping on and hoping
- Up to 8 saddlebags, and one key to unload them all into the ship
- Hunger, grazing, and hay for the haynet on the outside of the ship
- Health, dying, and lightning
- A different coat for every pegasus
- It stays out of water and other hazards by itself
- With Company R&D, pegasi left at the Company stay there
- Settings for nearly everything

Multiplayer hasn't been tested yet. The store page lists what else hasn't.
