# Changelog

## 1.0.0

- Skips the loader's fixed idle waits (0.2 s, 1 s and 3 s) after the world has loaded: about 2.3 s shorter loads in tests, same game.
- Logs each load time to the RedLoader log and `Mods/SotfOptifine/load.csv`.
- `optifine_bench`, `optifine_load` and `optifine_dump` console commands for measuring.
