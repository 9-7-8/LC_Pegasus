# Wiki: things to check in the game

The code can't settle these, or they haven't been tried. The pages mark some as *Not confirmed*. When one has been checked, update the page and take it off this list.

| Page | What it says, or doesn't know | How to check it |
|---|---|---|
| What-You-Keep-and-Lose | `FigurinesWhenLeaving`: tame pegasi outdoors become figurines as the ship leaves, including when the whole crew dies, and with a second player. (`PutAwayWhenLeaving`, the jar version before 0.3.0, was **checked 2026-11-29** with one player) | Leave tame pegasi outdoors, take off each way, and check the figurines in orbit and after landing. Do it with a second player too |
| What-You-Keep-and-Lose | The whole crew dies: are figurines on the ship kept? | With a figurine on the ship, have everyone die. Look in orbit |
| What-You-Keep-and-Lose | You're fired: what happens to pegasi at the Company, with `KeepScrap` on and off? (**Checked 2026-11-29**: the ship's jars and their pegasi were lost, before 0.3.0; figurines are thrown out the same way) | Be fired with each setting (use a copied save) |
| What-You-Keep-and-Lose | You quit in orbit, or on a moon that isn't the Company: which pegasi come back? (**Checked 2026-11-29** with one player and Company R&D after 0.5.2: a real crash, and quitting, during a visit to the Company. See `tools/reload_test.sh`) | Restart the game fully each time, then check the names and coat numbers |
| Playing-Together | Everything on the page | Two players: ride and watch, get on at the same time, join late, disconnect while riding, and be teleported |
| Playing-Together | A save works for another host | Copy the save to another PC, along with Company R&D's if you use it |
| Problems-and-Fixes | Adding the mod to a save, updating it, and removing it | Try each on a copied save that has other mods' items |
| Riding-and-Flying | Monsters can still attack and grab riders, who then come off | Try a giant, an eyeless dog, an earth leviathan and an Old Bird while riding |
| Riding-and-Flying | Riders can use, swap and drop items, and scan | Try each one while riding, on the ground and in the air |
| Riding-and-Flying | It turns back at the edges and the height limit, on lots of moons | Fly to every edge, and as high as it goes, on several moons, including modded ones |
| Creature-Pegasus | Which animation means what, and that it looks right for other players | Watch each one, then again with a second player |
| Old-Jars | Loading a real save from 0.2.0 or older: each jar is paid back once (its old price), a full one becomes a figurine where it stood, and other mods' items in the save don't change | Copy an old save with empty and full jars and other mods' items, load it, and check the credits, figurines and items |
| Item-Saddlebag | Everything, with two players: loading and unloading each other's items, a client unloading, and scrap totals on both games | Two players. Compare the totals and what's in the ship on both games |
| Item-Saddlebag | Unusual items: ones with batteries or lights, weapons, belt bags and other mods' items | Put each one in a bag, take it out, and use it |
| Item-Saddlebag | The whole list of collected scrap at the end of the day | Unload scrap, then leave, and read the end-of-day screen |
| Food-and-Haynet | A pegasus can reach the net on every moon, including modded ones, and with mods that change the ship | Land on each moon with a hungry pegasus near the net |
| Food-and-Haynet | What a real trip uses, and what hay costs for each trip | Play some real trips, and write down the food before and after |
| Wild-Pegasi | The fall table (worked out from the game's code and one measured fall) | Fall from several heights, on flat ground and on slopes |
| Wild-Pegasi | Wild ones turn up in sensible places on every moon, including modded ones | Set the chance to 100%, and land on lots of moons |
| Health-and-Danger | What each monster does to a rider and the pegasus, including the kidnapper fox | Try each outdoor monster while riding |
| Health-and-Danger | Lightning when the rider is carrying the metal scrap | Ride with metal scrap on a stormy moon |
| What-You-Keep-and-Lose | Company R&D keeps what was in **several** full bags, and after restarting the game. (**Checked 2026-11-29** with one player and one item, after a trip to another moon: `selftest.sh rnd`) | Leave one there with full bags, then come back. Do it again after restarting the game |
| Wandering-and-Scanning | It stays out of hazards on every moon, including modded ones and flooded ones | Land on each moon, get off it near hazards, and watch it for a while. Do it on a flooded moon until the water rises over its spot |
| Wandering-and-Scanning | The whistle with two players: who hears it, and every tame one in range coming to the player who whistled | Two players: each whistles from different places, outdoors and in the ship |
| Food-and-Haynet | A starving pegasus walking to the haynet, or out of the ship to graze and back, on several moons | Let one starve in the ship and outdoors, with and without hay |
| Staying-at-the-Company | One left at the Company with Company R&D is at 100% food when you come back | Leave a hungry one there, go to another moon, come back and scan |
| Health-and-Danger | Coming off high up some other way (a monster grabbing the rider, the ship leaving) never kills | Ride high and get grabbed, or ride outdoors as the ship takes off |
