# Optifine

Shorter loading screens. After the world has finished loading, the game's loader still waits a few fixed seconds before it lets you in. Optifine skips those idle waits. That's all it changes: graphics, gameplay and saves stay exactly as they are.

Single player and multiplayer. Only the players who want it need it. Requires [RedLoader](https://github.com/ToniMacaroni/RedLoader) 0.8.6.

## What it skips

When a save loads, the game's loader adds three pauses that don't wait on any work:

| Wait | Where | Length |
|---|---|---|
| Before each scene step | the scene loader | 0.2 s |
| After each scene step, before cleanup | the scene loader | 1.0 s |
| Before the final "world ready" trigger | the main scene trigger | 3.0 s |

Optifine sets them to zero. All the loading work still happens in the same order.

![The loading timeline with and without the idle waits](screenshots/2-what-it-skips.png)

## Measured

The same save, the same PC, eight launches taking turns with the setting on and off. Times are from the click on "Load" to the moment you are in the world.

| | Run 1 | Run 2 | Run 3 | Run 4 | Average of warm runs |
|---|---|---|---|---|---|
| Off | 57.2 s (cold) | 47.9 s | 48.0 s | 47.7 s | **47.9 s** |
| On | 45.2 s | 45.7 s | 46.1 s | 45.4 s | **45.6 s** |

![Load time with the setting off and on](screenshots/1-load-times.png)

That is about **2.3 s (5%) less on every load**, and it was faster in every single run. Your numbers depend on your disk and CPU; the mod writes every load time to `Mods/SotfOptifine/load.csv` so you can check for yourself.

In multiplayer the host and a joining player each skip their own waits. A host and a client were tested together with it on both sides, and the client joined and played normally.

## What was tried and left out

Several other engine settings were tested with the same method and gave **no measurable gain**, so they are not in the mod. These included asset loading priority, texture upload time slices and buffer size, worker thread counts, garbage collection tuning and physics transform syncing. The game already sets most of these sensibly. A mod that changes them can only claim a speed-up it can't show, and Optifine doesn't do that.

During the tests, Optifine's frame-hitch tracker found a 150 ms stutter every 20 seconds. It was caused by another mod (Joyride), which has since been fixed in Joyride 1.0.10.

## Settings

In the mod settings:

- **Skip the loader's idle waits** (`trim_waits`, on by default). Turn it off to get the original waits back.
- **Log load times** (`load_report`, on by default). Writes a line like `LOAD 45.42s [trim_waits=on]` to the RedLoader log and appends it to `Mods/SotfOptifine/load.csv`.

## Commands

For testing, in the console (F1):

| Command | What it does |
|---|---|
| `optifine_bench [seconds] [label]` | Measures frame times for that long (30 s by default) without the frame cap: average fps, 1% low, worst frame, and every hitch over 50 ms with how much memory the garbage collector freed. Also appended to `Mods/SotfOptifine/bench.csv` |
| `optifine_load` | Prints the last load's timeline, phase by phase |
| `optifine_dump` | Prints the engine settings the game chose (loading, threads, GC, physics) |

## Install

Copy the contents of the zip into the game folder, so that `Mods/SotfOptifine.dll` and `Mods/SotfOptifine/manifest.json` end up in the game's `Mods` folder.

## Building

`dotnet build -c Release`. The project expects the game in the default Steam folder; pass `-p:GameDir=...` if yours is elsewhere. The release zip is written to `ReleaseBuild/`.

## License

MIT
