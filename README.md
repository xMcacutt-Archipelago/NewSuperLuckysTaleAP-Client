# New Super Lucky's Tale - AP Client

![Logo](logo.png)

## Install Guide
1. Download [BepinEx](https://Github.com/BepInEx/BepInEx/releases) 5.4 for x64 architecture
2. Extract all files into your `New Super Luckys Tale` directory (next to the executable)
3. Launch the game
4. Close the game
5. Go to BepinEx/config and open `BepinEx.cfg` in a text editor
6. Change HideManagerGameObject to true
7. Download the [latest release of this mod](https://Github.com/xMcacutt-Archipelago/NewSuperLuckysTaleAP-Client/releases)
8. Extract the release into the `bepinex/plugins` folder in your game folder and launch the game.

## Connection Guide
1. Go to `BepinEx/config` and open `nslt_archipelago.cfg` in a text editor
2. Configure your settings (including connection info)
3. When your connection info is entered, press Start Game on the main menu.
4. The mod will reload the config when you press the button without needing to restart the game.

## Update Notation
For all implementations, I use a modified semantic versioning system so you know when you need to update.
Updates are listed as `X.Y.Z`. 

When `X` changes, there is a full rewrite

When `Y` changes, the apworld has been changed in a way that breaks the client so you should avoid updating until after 
you have finished any existing multiworlds

When `Z` changes, the change is a bugfix or additional functionality on the client (or sometimes apworld) which is non-breaking.
You can safely update.

## Troubleshooting
NOTE THAT THIS GAME LOGS A LOT OF GARBAGE INCLUDING MANY ERRORS THAT ARE
VANILLA BUGS AND NOT RELATED TO MODDING.

#### If you are comfortable reading the logs:
1. Go to `BepinEx/config` and open `BepinEx.cfg` in a text editor
2. Enable Console.Logging
3. Relaunch the game
4. Do the thing that caused a bug
5. Look at the console window.

#### Otherwise:
1. Do the thing that caused a bug.
2. CLOSE THE GAME AND DO NOT RELAUNCH!!!
3. Go to `C:\Users\YOUR_USER\AppData\LocalLow\Playful Studios`
4. Send your output_log.txt file
5. Go to the plugin folder (where you extracted the plugin files)
6. Send your aplog.txt file

If you are not using Windows, you'll have to figure out where the log is for yourself

## Saves
If something bricks your playthrough, the easiest way to reset is to delete your save.
You may have to do some things again. 
Your saves are located in the `New Super Luckys Tale` directory next to your vanilla save in a folder called Archipelago.

There are two files that make up an Archipelago save. 
1. `SEED_SLOT.json`
2. `SEED_SLOT`

- The file with no extension is the game's save data (what you've done in the game)
- The json file is the Archipelago save data (what you've been sent)
For compatibility with other distributors, the steam path is not used for the json file, 
and instead they sit in the Archipelago folder in SavesDir

If you're having an issue with receiving items, you can delete just the json file.

If you're having an issue with game progression, you can delete just the extensionless file.

## Implementation Details

THIS SECTION IS SUBJECT TO CHANGE WITH FUTURE RELEASES

### Progression & Goals
There is currently only one goal, Defeat Jinx.
To do this, you'll need to open the Jinx door by finding Pages throughout the multiworld.
The number of Pages required to open each boss door can be changed in the yaml.

All hub worlds are accessible from the start of the game along with one core level.
Universal Tracker is recommended so you can see which levels are available at any time.

Optionally, you can require bosses to ensure that you must beat each boss before the Jinx door will open.

### Items
Each level is blocked by a door. To unlock the door, you'll need the `unlock item` for that level.
Scattered throughout the multiworld, you'll also find the aforementioned Pages used to unlock boss doors, as well as 
health, extra lives, and optionally medals (more on those later).

Additionally, each hub contains some `Fox Holes` leading to smaller puzzle levels.
The `Fox Holes` for a given hub can be unlocked by receiving their `unlock item`.

#### Move Randomization
As of 1.2.0, courtesy of Chibi_cal working through the logic for each location, you may now optionally start without the
ability to double jump, tail swipe, dive, or burrow.
- You must have either dive or burrow to access Fox Holes.
- You must have dive to activate buttons.
- You must have tail swipe to activate switches.
Any issues regarding the logic should be reported to me (Matt) through a Github issue OR the discord thread.

### Locations
Each core level contains four `Clover pages`. Collecting each of the `LUCKY`, `Hidden`, `Level`, and `Coin` pages will send a check.
Additionally, each `letter` collected for the `LUCKY page` will send its own check.

The puzzle levels and bosses also each have a check for their completion.

As of 1.2.0, all tickets in Carnival Court are also valid locations. These are:
- High Striker
- Bumper Cars
- Fortune Teller
- Target Practice
- Whack-A-Mole
- Arena Fight
- Chicken Race

### Foxington
In your options, you can include `Foxington` which opens up the hub from the start.
You can't go into any of CH1P's platforming levels until you receive the `CH1P - Fox Holes` and
you can't go into any of Anna Lyd's marble levels until you receive the `Lyd - Fox Holes`. 

The three boss fights in `Foxington` are unlocked via `Medals`. When including `Foxington`, you also specify a number of 
`Medals` needed per boss to unlock that boss `Fox Hole` in `Foxington`.

### Level Warping
As of 1.2.0, you can now warp to levels using the level warp UI. This can be toggled with `F6`.
Navigate through the menu with `I` to go up, and `O` to go down. You can select a level with `P` to warp to it.
Only levels you have unlocked will be available in this menu.

Along with this update, most cutscenes should be removed from the start of levels. If you encounter any bugs related to this, report them in the discord thread OR as a Github issue.

## Future Plans

- Shopsanity
- Cosmetic unlocks
- Diamondsanity
- Lifesanity
- Level Rando