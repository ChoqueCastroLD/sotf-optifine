using System.Diagnostics;
using System.Text;
using HarmonyLib;
using Sons.Gui;
using Sons.Loading;
using Sons.Utils;
using UnityEngine.Scripting;

namespace SotfOptifine;

// How long a load takes, phase by phase (click or launch -> player in the world), and the loader's idle waits skipped.
// The loader waits fixed times after the work is done (0.2 s before, 1 s cleanup, 3 s before the loading screen closes);
// measured over alternating launches, skipping them saves those seconds and changes nothing else.
public static class Load
{
    public static bool Active { get; private set; }
    static readonly Stopwatch Clock = new();
    static readonly List<(string what, double ms)> Phases = new();
    static string _last = "no load measured yet";
    static bool _initSeen;
    const double TimeoutMs = 15 * 60 * 1000;

    public static string LastReport => _last;

    public static void Begin(string why)
    {
        if (Active) { Mark(why); return; }
        Active = true;
        Phases.Clear();
        _initSeen = false;
        Clock.Restart();
        Mark(why);
        Core.Safe(Unlock.Begin);
    }

    public static void Mark(string what)
    {
        if (!Active) return;
        var ms = Clock.Elapsed.TotalMilliseconds;
        Phases.Add((what, ms));
    }

    public static void Tick()
    {
        if (Clock.Elapsed.TotalMilliseconds > TimeoutMs) End("timeout", restoreOnly: true);
    }

    public static void End(string why, bool restoreOnly)
    {
        if (!Active) return;
        Core.Safe(Unlock.End);
        Mark(why);
        Active = false;
        Clock.Stop();
        if (restoreOnly && why != "player in world") return;
        var sb = new StringBuilder();
        sb.Append($"LOAD {Clock.Elapsed.TotalSeconds:F2}s [");
        sb.Append(Flags());
        sb.Append("]");
        double prev = 0;
        foreach (var (what, ms) in Phases)
        {
            sb.Append($"\n   {ms / 1000,7:F2}s (+{(ms - prev) / 1000:F2}) {what}");
            prev = ms;
        }
        _last = sb.ToString();
        if (!(Config.LoadReport?.Value ?? true)) return;
        Core.Log(_last);
        Csv.Append("load.csv", "utc,seconds,flags", $"{DateTime.UtcNow:o},{Clock.Elapsed.TotalSeconds:F3},{Flags()}");
    }

    public static string Flags() => "trim_waits=" + (Config.Trim ? "on" : "off") + " unlock=" + (Config.Unlock ? "on" : "off");

    // --- Hooks into the game's own loading pipeline (timeline marks + diagnostics) ---

    [HarmonyPatch(typeof(LoadMenu), nameof(LoadMenu.LoadSlotActivated))]
    static class OnLoadClicked
    {
        static void Prefix() => Core.Safe(() => Begin("load slot clicked"));
    }

    [HarmonyPatch(typeof(LoadScene), nameof(LoadScene.Initialize))]
    static class OnLoadSceneInit
    {
        static void Postfix(LoadScene __instance) => Core.Safe(() =>
        {
            if (!__instance._isMainSceneLoad || !Active || _initSeen) return;
            _initSeen = true;
            Mark($"LoadScene.Initialize delay={__instance._delay:F2}s cleanupDelay={__instance._cleanupDelay:F2}s " +
                 $"scaledTime={__instance._useScaledTime} warmups={__instance._shaderCollectionWarmUps?.Count ?? 0} scenes={__instance.SceneCount}");
            if (!Config.Trim) return;
            __instance._delay = 0f;
            __instance._cleanupDelay = 0f;
        });
    }

    [HarmonyPatch(typeof(LoadScene), nameof(LoadScene.SetCompleted), new Type[0])]
    static class OnLoadSceneDone
    {
        static void Postfix(LoadScene __instance) => Core.Safe(() => { if (__instance._isMainSceneLoad) Mark("LoadScene.SetCompleted"); });
    }

    [HarmonyPatch(typeof(MainSceneLoadingTrigger), nameof(MainSceneLoadingTrigger.OnEnable))]
    static class OnTriggerEnable
    {
        static void Postfix(MainSceneLoadingTrigger __instance) => Core.Safe(() =>
        {
            Core.Log($"MainSceneLoadingTrigger completeWait={__instance._completeWaitTrigger:F2}s");
            if (Config.Trim) __instance._completeWaitTrigger = 0f;
        });
    }

    [HarmonyPatch(typeof(MainSceneLoadingTrigger), nameof(MainSceneLoadingTrigger.Completed))]
    static class OnTriggerCompleted
    {
        static void Postfix() => Core.Safe(() => Mark("MainSceneLoadingTrigger.Completed"));
    }
}

public static class Csv
{
    public static void Append(string file, string header, string line) => Core.Safe(() =>
    {
        var dir = Path.Combine(RedLoader.Utils.LoaderEnvironment.ModsDirectory, "SotfOptifine");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, file);
        if (!File.Exists(path)) File.WriteAllText(path, header + "\n");
        File.AppendAllText(path, line + "\n");
    });
}
