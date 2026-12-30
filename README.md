# Better Beavers

Better Beavers is a Timberborn mod that gives workers a hat that fits their job, and beavers more variety in fur, paws, tails and size. Small moves such as waving, yawning and cheering bring the town to life. It only changes how beavers look and move.

[Steam Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3865503717) · [mod.io page](https://mod.io/g/timberborn/m/better-beavers) · [All my Timberborn mods](https://github.com/IsaacMujica/timberborn-mods)

![Folktails workers with hats of their jobs](pictures/01-folktails-workers.jpg)

## What it does for players

- **Hats for jobs that had none:** 35 hats for 60 workplaces of the game.
- **Hats for beavers without a job:** 8 for each faction, until they find work.
- **Fur, paws and tails:** 12 markings and 4 coat tones for each faction.
- **Size:** some beavers are a little smaller or larger.
- **Small moves:** beavers wave when they meet, yawn on the way to bed, stretch when they wake up and shake off the water. Hurt beavers limp, thirsty ones pant.
- **Town events:** they clap for a finished building, cheer when the Wonder starts, point at fireworks and slap their tails when a badtide comes.
- **At seats:** they talk by the Campfire and may gnaw a stick on the Bench. They read in [Beaver Library](https://github.com/IsaacMujica/timberborn-beaver-library)'s library and hold a drink at the Tonic Bar of [Decor and Leisure](https://github.com/IsaacMujica/timberborn-decor-and-leisure), if you have those mods.
- **Kits and bots:** kits hop and clap at the dance hall. Bots salute when they get a job.

Folktails wear leaves, bark, straw and flowers. Iron Teeth wear metal, oilskin and cloth caps.

![Folktails panting, reading, drinking, gnawing a stick and talking](pictures/07-folktails-moves.jpg)

![Iron Teeth shaking off water, slapping the tail, pointing, clapping and cheering](pictures/08-iron-teeth-moves.jpg)

![Iron Teeth workers](pictures/02-iron-teeth-workers.jpg)

![Folktails without a job](pictures/03-no-job.jpg)

![Iron Teeth without a job](pictures/04-no-job-iron-teeth.jpg)

## Requirements

- Timberborn 1.1.2.9 or newer
- [Package Beaver](https://steamcommunity.com/sharedfiles/filedetails/?id=3865357342) 0.14.0.7 or newer ([its code](https://github.com/IsaacMujica/timberborn-package-beaver)), which needs [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=3284904751)
- Optional: [Mod Settings](https://steamcommunity.com/sharedfiles/filedetails/?id=3283831040) 1.1.1 or newer, for the switches
- Optional: Beaver Library and Decor and Leisure, for the book and the drink

It saves nothing in your settlement, so you can remove it at any time. Bots get no hats or fur, and kits keep their fur when they grow up.

## How it works

Each look is one small file in `mod/BeaverLooks`. Package Beaver reads these files and dresses the beavers.

- **Who gets what.** The same beaver always gets the same answer for a look, so nobody changes at the next load. Don't rename the ids: beavers would change.
- **Job hats** follow the workplace. Jobs that already have a hat in the game keep it.
- **How many.** By the numbers in the files, about 40% of the adults without a job wear a hat, 42% of the beavers have a marking, 32% another coat tone and 30% another size.
- **One picture for adults and kits.** The markings are see-through pictures of 512 x 512, drawn over the game's fur.

![Folktails markings](pictures/05-fur-folktails.jpg)

![Iron Teeth markings, with rails along the back](pictures/06-fur-iron-teeth.jpg)

### The moves

- `mod/BeaverPoses` says how a body moves, and what it holds: a stick, a cup, a book or a tongue.
- `mod/BeaverMoments` says when a pose plays: at an event, a need or a meeting, how often and for whom.
- `mod/BeaverActions` puts a pose on the seats of a building.

| Move | When |
|---|---|
| Wave | two beavers meet: 3 in 10 times, at most every 6 hours |
| Yawn, stretch | on the way to bed, after waking up: half of the times each |
| Limp, pant | as long as a beaver is hurt or thirsty |
| Shake | it leaves the water |
| Bow | somebody died within 5 tiles |
| Clap, point | a building is finished within 8 tiles, a firework within 20 |
| Cheer, tail slap | the Wonder starts, a badtide starts |
| Talk, gnaw | on a seat of the Campfire, on the Bench |
| Read, drink | on a seat of the library, at the Tonic Bar |
| Hop, clap | kits that wander about, kits near the Dance Hall or Dance Pit |
| Salute, wake up | a bot gets a job, a bot that had run dry is filled again |

Moves that play once, such as waving, don't start above speed x3. Longer ones, such as limping, go on at any speed. Only beavers on the screen play them, apart from the seats.

The code only adds the settings page. It isn't loaded when Mod Settings or Package Beaver is missing.

The cost of the moves, measured in one large town at x3 with the four switches on and off, six pairs in one start of the game: 0.77 ms more per frame, with an uncertainty of 2.1 ms either way, at about 36 ms per frame. So no loss was measurable, but a small one can't be ruled out. The cost of the hats and fur is not part of this. Hats far from the camera aren't drawn; the distance is a setting of Package Beaver.

## Settings

With Mod Settings installed. All are on by default and can be changed while playing.

| Setting | What it switches |
|---|---|
| Hats for jobs | the 35 job hats |
| Hats for beavers without a job | the 16 other hats |
| Fur markings, coat tones and sizes | markings, tones and sizes |
| Everyday moves | waving, yawning, stretching, limping, panting, shaking, bowing |
| Town events | cheering, clapping, tail slaps, pointing |
| At seats | talking, gnawing, drinking, reading |
| Kits and bots | hopping and clapping kits, saluting and waking bots |

## Build

`./build.sh <output folder>` builds the two code files. It needs only .NET: `stubs/` holds the names that the code calls. Put `DapperBeavers.dll` and `DapperBeavers.ModSettings.bin` beside the content of `mod/`, in a folder named `DapperBeavers`. That was the mod's first name, and its Id and files keep it.

`mod/` holds the finished models and pictures. The scripts that drew them are not here, because they need measures of the game's own beaver. No game files are in this repository.

## Report a problem

Post in the Discussions tab of the [Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3865503717) and attach your full log:

1. Close the game right after the problem happens, because the log is replaced each time the game starts.
2. Press Win+R, paste `%USERPROFILE%\AppData\LocalLow\Mechanistry\Timberborn` and press Enter.
3. Take `Player.log`, or `Player-prev.log` if you already restarted the game.
4. If the game showed an error window, also take the newest zip from `Documents\Timberborn\Error reports`.
5. Upload the files to a file host and paste the link in your post, with what you were doing and your mod list.

## About

- Version described: 0.3.0.1. The version history is in the Workshop page's Change Notes.
- Made with the help of AI: AI tools were used to write, test and document this mod.
- Licence: [MIT](LICENSE). You may reuse and change this code if you keep the copyright notice. It covers this repository only, not the game or other mods.
- This is a fan-made mod. It is not made or endorsed by Mechanistry.
