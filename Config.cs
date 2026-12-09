using RedLoader;

namespace SotfOptifine;

public static class Config
{
    public static ConfigCategory Category;
    public static ConfigEntry<bool> TrimWaits, LoadReport;

    public static bool Trim => TrimWaits?.Value ?? true;

    public static void Init()
    {
        Category = ConfigSystem.CreateFileCategory("SotfOptifine", "Optifine", "SotfOptifine.cfg");
        TrimWaits = Category.CreateEntry("trim_waits", true, "Skip the loader's idle waits",
            "The loading screen sits idle for a few fixed seconds after the world is already loaded. Skip them.");
        LoadReport = Category.CreateEntry("load_report", true, "Log load times",
            "Write how long each load took, phase by phase, to the RedLoader log and Mods/SotfOptifine/load.csv.");
    }
}
