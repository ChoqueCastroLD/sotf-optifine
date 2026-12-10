# Optifine

Shorter loading screens: about **14 seconds less** on every load in our tests (61.9 s down to 47.8 s).

While a save loads, the game keeps the menu's frame pacing: vsync on every second refresh, a 30 fps cap, and the engine set to load "in the background". Unity sets the world up a few milliseconds at a time, once per frame, so the loader spends about half of the loading screen just waiting for the next frame. Optifine lifts those limits for the length of the load only, and puts back exactly what the game asked for the moment you are in the world. It also skips the fixed idle waits the loader adds after the world is ready.

That's all it changes: graphics, frame rate in game, gameplay and saves stay exactly as they are.

Single player and multiplayer. Only the players who want it need it. Requires [RedLoader](https://github.com/ToniMacaroni/RedLoader) 0.8.6.

## Full-speed loading (1.1.0)

| During a load | The game | With Optifine |
|---|---|---|
| Vsync | every second refresh | off |
| Frame cap | 30 fps | none |
| Background loading priority | below normal | high |

The loading screen draws more frames and the engine spends up to 50 ms per frame setting up the world instead of a few. As soon as you are standing in the world (or the load is abandoned), Optifine restores the values the game last asked for. We checked the frame pacing in the world after loading with the setting on and off: it is identical.

![Load time with 1.0.0 and 1.1.0](screenshots/3-full-speed-loading.png)

Same save, same PC, 15 mods installed, eight launches taking turns with the setting on and off:

| | Run 1 | Run 2 | Run 3 | Run 4 | Average |
|---|---|---|---|---|---|
| Off | 62.2 s | 61.9 s | 61.7 s | 61.7 s | **61.9 s** |
| On | 49.9 s | 46.9 s | 47.0 s | 47.3 s | **47.8 s** |

Faster in every run. The biggest part is the step after the world scene is loaded, which went from about 19 s to about 7.5 s. Your loading screen may run a bit warmer on the GPU for those seconds, as it is no longer capped.

## The idle waits it skips (1.0.0)

When a save loads, the game's loader adds three pauses that don't wait on any work:

| Wait | Where | Length |
|---|---|---|
| Before each scene step | the scene loader | 0.2 s |
| After each scene step, before cleanup | the scene loader | 1.0 s |
| Before the final "world ready" trigger | the main scene trigger | 3.0 s |

Optifine sets them to zero. All the loading work still happens in the same order.

![The loading timeline with and without the idle waits](screenshots/2-what-it-skips.png)

## Measured (idle waits)

The same save, the same PC, eight launches taking turns with the setting on and off. Times are from the click on "Load" to the moment you are in the world.

| | Run 1 | Run 2 | Run 3 | Run 4 | Average of warm runs |
|---|---|---|---|---|---|
| Off | 57.2 s (cold) | 47.9 s | 48.0 s | 47.7 s | **47.9 s** |
| On | 45.2 s | 45.7 s | 46.1 s | 45.4 s | **45.6 s** |

![Load time with the setting off and on](screenshots/1-load-times.png)

That is about **2.3 s (5%) less on every load**, and it was faster in every single run. Your numbers depend on your disk and CPU; the mod writes every load time to `Mods/SotfOptifine/load.csv` so you can check for yourself.

In multiplayer the host and a joining player each speed up their own load. A host and a client were tested together with 1.1.0 on both sides, and the client joined and played normally.

## What was tried and left out

Several other engine settings were tested with the same method and gave **no measurable gain**, so they are not in the mod. These included asset loading priority, texture upload time slices and buffer size, worker thread counts, garbage collection tuning and physics transform syncing. The game already sets most of these sensibly. A mod that changes them can only claim a speed-up it can't show, and Optifine doesn't do that.

During the tests, Optifine's frame-hitch tracker found a 150 ms stutter every 20 seconds. It was caused by another mod (Joyride), which has since been fixed in Joyride 1.0.10.

## Settings

In the mod settings:

- **Load at full speed** (`unlock_loading`, on by default). Turn it off to keep the game's frame cap and vsync during loading.
- **Skip the loader's idle waits** (`trim_waits`, on by default). Turn it off to get the original waits back.
- **Log load times** (`load_report`, on by default). Writes a line like `LOAD 47.82s [trim_waits=on unlock=on]` to the RedLoader log and appends it to `Mods/SotfOptifine/load.csv`.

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
