using System.Globalization;
using SonsSdk;
using SonsSdk.Attributes;
using SUI;

namespace SotfOptifine;

public class SotfOptifineMod : SonsMod
{
    protected override void OnInitializeMod() => Config.Init();

    protected override void OnSdkInitialized()
    {
        SettingsRegistry.CreateSettings(this, null, typeof(Config));
        Core.Boot();
    }

    static string[] Args(string a) => (a ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

    // optifine_bench <seconds> [label]
    [DebugCommand("optifine_bench")]
    static void BenchCmd(string a)
    {
        var p = Args(a);
        var s = p.Length > 0 && double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 30;
        Bench.Start(s, p.Length > 1 ? string.Join(" ", p.Skip(1)) : null);
    }

    // Logs every engine value the mod looks at (and the game's own choices).
    [DebugCommand("optifine_dump")]
    static void DumpCmd(string a) => Engine.Dump("command");

    // Prints the last load timeline.
    [DebugCommand("optifine_load")]
    static void LoadCmd(string a) => Core.Log(Load.LastReport);
}
