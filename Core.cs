using RedLoader;
using SonsSdk;
using TheForest.Utils;

namespace SotfOptifine;

public static class Core
{
    static HarmonyLib.Harmony _h;
    static LemonAction _upd;
    static LemonAction<ESonsScene> _scene;
    static LemonAction _gameStart;
    static readonly HashSet<string> Seen = new();

    public static void Boot()
    {
        if (AppDomain.CurrentDomain.GetData("optifine.stop") is Action old) Safe(old);
        _h = new HarmonyLib.Harmony("sotfoptifine");
        // One class at a time: a hook the game update broke must not take the others down.
        foreach (var t in HarmonyLib.AccessTools.GetTypesFromAssembly(typeof(Core).Assembly))
            if (t.GetCustomAttributes(typeof(HarmonyLib.HarmonyPatch), false).Length > 0)
                Safe(() => _h.CreateClassProcessor(t).Patch());
        _upd = () => Safe(Tick);
        _scene = s => Safe(() => Scene(s));
        _gameStart = () => Safe(() => Load.Mark("OnGameStart"));
        GlobalEvents.OnUpdate.Subscribe(_upd);
        SdkEvents.OnSonsSceneInitialized.Subscribe(_scene);
        SdkEvents.OnGameStart.Subscribe(_gameStart);
        AppDomain.CurrentDomain.SetData("optifine.stop", (Action)Stop);
    }

    static void Stop()
    {
        Load.End("mod reload", restoreOnly: true);
        GlobalEvents.OnUpdate.Unsubscribe(_upd);
        SdkEvents.OnSonsSceneInitialized.Unsubscribe(_scene);
        SdkEvents.OnGameStart.Unsubscribe(_gameStart);
        _h?.UnpatchSelf();
    }

    static void Scene(ESonsScene s)
    {
        switch (s)
        {
            case ESonsScene.Loading: Load.Begin("Loading scene"); break;
            case ESonsScene.Game: Load.Mark("Game scene initialized"); break;
            case ESonsScene.Title: Load.End("back to title", restoreOnly: true); break;
        }
    }

    // Only does real work while a load is in progress or a benchmark runs.
    static void Tick()
    {
        if (Load.Active)
        {
            Load.Tick();
            Unlock.Tick();
            if (LocalPlayer.IsInWorld) Load.End("player in world", restoreOnly: false);
        }
        if (Bench.Running) Bench.Tick();
    }

    public static void Log(object o) => RLog.Msg("[Optifine] " + o);

    public static void Err(Exception e)
    {
        if (Seen.Add(e.Message)) RLog.Error("[Optifine] " + e);
    }

    public static void Safe(Action a)
    {
        try { a(); }
        catch (Exception e) { Err(e); }
    }
}
