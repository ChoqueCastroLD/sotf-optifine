namespace SotfOptifine;

// While a save loads, the game keeps its menu frame pacing: vsync every second refresh, a 30 fps cap and
// "below normal" background loading, which lets Unity set up the world's objects for only a few milliseconds per frame.
// The rest of each frame the main thread sleeps, waiting for the next refresh. For the length of the load only, this
// turns vsync and the cap off and lets Unity integrate up to 50 ms per frame; everything is put back exactly as it was
// the moment the player is in the world (or the load is abandoned).
public static class Unlock
{
    static bool _on;
    static int _vsync, _fps;
    static ThreadPriority _prio;

    public static void Begin()
    {
        if (_on || !Config.Unlock) return;
        _vsync = QualitySettings.vSyncCount;
        _fps = Application.targetFrameRate;
        _prio = Application.backgroundLoadingPriority;
        _on = true;
        Apply();
        Load.Mark($"unlocked loading (was vsync={_vsync} fps cap={_fps} priority={_prio})");
    }

    // The game sets its own pacing again while loading (and the player's in-game settings near the end). Each value it
    // writes is remembered as the one to restore, and ours is put back (three property reads per frame, during loads only).
    public static void Tick()
    {
        if (!_on) return;
        bool changed = false;
        if (QualitySettings.vSyncCount is var v && v != 0) { _vsync = v; changed = true; }
        if (Application.targetFrameRate is var f && f != -1) { _fps = f; changed = true; }
        if (Application.backgroundLoadingPriority is var p && p != ThreadPriority.High) { _prio = p; changed = true; }
        if (changed) Apply();
    }

    static void Apply()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.backgroundLoadingPriority = ThreadPriority.High;
    }

    public static void End()
    {
        if (!_on) return;
        _on = false;
        // Back to exactly what the game last asked for.
        QualitySettings.vSyncCount = _vsync;
        Application.targetFrameRate = _fps;
        Application.backgroundLoadingPriority = _prio;
        Load.Mark($"restored vsync={_vsync} fps cap={_fps} priority={_prio}");
    }
}
