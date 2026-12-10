using RedLoader;

namespace SotfOptifine;

public static class Config
{
    public static ConfigCategory Category;
    public static ConfigEntry<bool> TrimWaits, LoadReport, UnlockLoading;

    public static bool Trim => TrimWaits?.Value ?? true;
    public static bool Unlock => UnlockLoading?.Value ?? true;

    public static void Init()
    {
        Category = ConfigSystem.CreateFileCategory("SotfOptifine", "Optifine", "SotfOptifine.cfg");
        TrimWaits = Category.CreateEntry("trim_waits", true, "Skip the loader's idle waits",
            "The loading screen sits idle for a few fixed seconds after the world is already loaded. Skip them.");
        UnlockLoading = Category.CreateEntry("unlock_loading", true, "Load at full speed",
            "While a save loads, turn off vsync and the 30 fps menu cap and let the engine set up the world in bigger steps. Restored as soon as you are in the world.");
        LoadReport = Category.CreateEntry("load_report", true, "Log load times",
            "Write how long each load took, phase by phase, to the RedLoader log and Mods/SotfOptifine/load.csv.");
    }
}
