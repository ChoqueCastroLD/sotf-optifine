# Changelog

## 1.1.1
- Runs only on the official RedLoader. On the Modstoke loader it now stays off and says so in the log: "This mod requires official RedLoader, you can install it using the SOTF Mods Launcher at https://sotf-mods.com/launcher".

## 1.1.0

- Full-speed loading: while a save loads, vsync and the 30 fps cap are lifted and the engine loads at high priority, so it sets the world up in bigger steps. About 14 s shorter loads in tests (61.9 s down to 47.8 s). Everything is put back exactly as the game had it as soon as you are in the world. New setting `unlock_loading` (on by default).

## 1.0.0

- Skips the loader's fixed idle waits (0.2 s, 1 s and 3 s) after the world has loaded: about 2.3 s shorter loads in tests, same game.
- Logs each load time to the RedLoader log and `Mods/SotfOptifine/load.csv`.
- `optifine_bench`, `optifine_load` and `optifine_dump` console commands for measuring.
