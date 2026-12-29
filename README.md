# Better Beavers

Better Beavers is a Timberborn mod that gives workers a hat that fits their job, and beavers more variety in fur, paws, tails and size. It only changes how they look.

[Steam Workshop page](https://steamcommunity.com/sharedfiles/filedetails/?id=3865503717) · [mod.io page](https://mod.io/g/timberborn/m/better-beavers) · [All my Timberborn mods](https://github.com/IsaacMujica/timberborn-mods)

![Folktails workers with hats of their jobs](pictures/01-folktails-workers.jpg)

## What it does for players

- **Hats for jobs that had none:** 35 hats for 60 workplaces of the game.
- **Hats for beavers without a job:** 8 for each faction, until they find work.
- **Fur, paws and tails:** 12 markings and 4 coat tones for each faction.
- **Size:** some beavers are a little smaller or larger.

Folktails wear leaves, bark, straw and flowers. Iron Teeth wear metal, oilskin and cloth caps.

![Iron Teeth workers](pictures/02-iron-teeth-workers.jpg)

![Folktails without a job](pictures/03-no-job.jpg)

![Iron Teeth without a job](pictures/04-no-job-iron-teeth.jpg)

## Requirements

- Timberborn 1.1.2.9 or newer
- [Package Beaver](https://steamcommunity.com/sharedfiles/filedetails/?id=3865357342) 0.9.0.0 or newer ([its code](https://github.com/IsaacMujica/timberborn-package-beaver)), which needs [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=3284904751)
- Optional: [Mod Settings](https://steamcommunity.com/sharedfiles/filedetails/?id=3283831040) 1.1.1 or newer, for the switches

It saves nothing in your settlement, so you can remove it at any time. Bots stay as they are, and kits keep their fur when they grow up.

## How it works

Each look is one small file in `mod/BeaverLooks`. Package Beaver reads these files and dresses the beavers.

- **Who gets what.** The same beaver always gets the same answer for a look, so nobody changes at the next load. Don't rename the ids: beavers would change.
- **Job hats** follow the workplace. Jobs that already have a hat in the game keep it.
- **How many.** By the numbers in the files, about 40% of the adults without a job wear a hat, 42% of the beavers have a marking, 32% another coat tone and 30% another size.
- **One picture for adults and kits.** The markings are see-through pictures of 512 x 512, drawn over the game's fur.

![Folktails markings](pictures/05-fur-folktails.jpg)

![Iron Teeth markings, with rails along the back](pictures/06-fur-iron-teeth.jpg)

The code only adds the settings page. It isn't loaded when Mod Settings or Package Beaver is missing.

Not measured: the cost in FPS. Hats far from the camera aren't drawn; the distance is a setting of Package Beaver.

## Settings

With Mod Settings installed. All are on by default and can be changed while playing.

| Setting | What it switches |
|---|---|
| Hats for jobs | the 35 job hats |
| Hats for beavers without a job | the 16 other hats |
| Fur markings, coat tones and sizes | the rest |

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

- Version described: 0.2.0.2. The version history is in the Workshop page's Change Notes.
- Made with the help of AI: AI tools were used to write, test and document this mod.
- Licence: [MIT](LICENSE). You may reuse and change this code if you keep the copyright notice. It covers this repository only, not the game or other mods.
- This is a fan-made mod. It is not made or endorsed by Mechanistry.
