using System.Diagnostics;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using TheForest.Utils;

namespace SotfOptifine;

// optifine_bench <seconds> [label]: frame-time sampler. Stand still at a fixed spot and view
// (or use the same freecam path) and compare runs with tweaks on/off.
public static class Bench
{
    public static bool Running { get; private set; }
    static readonly Stopwatch Clock = new();
    static readonly List<double> Frames = new(1 << 14);
    static readonly List<double> Cpu = new(1 << 14), Gpu = new(1 << 14);
    static double _len, _lastMs;
    static string _label;
    static bool _timing;
    static Il2CppStructArray<FrameTiming> _ft;
    static int _vsync, _fps, _gcG, _gcN;

    public static void Start(double seconds, string label)
    {
        if (Running) { Core.Log("bench already running"); return; }
        _len = Math.Clamp(seconds, 2, 600);
        _label = string.IsNullOrWhiteSpace(label) ? "-" : label.Replace(',', ' ');
        Frames.Clear(); Cpu.Clear(); Gpu.Clear();
        _timing = false;
        Core.Safe(() => { _timing = FrameTimingManager.IsFeatureEnabled(); _ft ??= new Il2CppStructArray<FrameTiming>(1); });
        // Uncapped while measuring (the game's vSync/cap would hide any difference), restored after.
        _vsync = QualitySettings.vSyncCount; _fps = Application.targetFrameRate;
        Core.Safe(() => { QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; });
        Clock.Restart();
        _lastMs = 0;
        Running = true;
        Core.Log($"bench start {_len:F0}s label={_label} frameTiming={_timing} inWorld={LocalPlayer.IsInWorld}");
    }

    public static void Tick()
    {
        // Real wall-clock frame interval (immune to timeScale and maximumDeltaTime clamping).
        var now = Clock.Elapsed.TotalMilliseconds;
        if (_lastMs > 0)
        {
            var dt = now - _lastMs;
            Frames.Add(dt);
            int g = 0, n = 0;
            Core.Safe(() => { g = Il2CppSystem.GC.CollectionCount(0); n = System.GC.CollectionCount(0) + System.GC.CollectionCount(2) * 1000; });
            if (dt > 50) Core.Log($"hitch {dt:F0}ms at {now / 1000:F2}s gameGC+{g - _gcG} modGC+{n - _gcN} heap={Il2CppSystem.GC.GetTotalMemory(false) / 1048576}MB");
            _gcG = g; _gcN = n;
        }
        _lastMs = now;
        if (_timing)
            Core.Safe(() =>
            {
                FrameTimingManager.CaptureFrameTimings();
                if (FrameTimingManager.GetLatestTimings(1, _ft) == 0) return;
                var t = _ft[0];
                Cpu.Add(t.cpuMainThreadFrameTime);
                Gpu.Add(t.gpuFrameTime);
            });
        if (now >= _len * 1000) Finish();
    }

    static void Finish()
    {
        Running = false;
        Core.Safe(() => { QualitySettings.vSyncCount = _vsync; Application.targetFrameRate = _fps; });
        if (Frames.Count < 10) { Core.Log("bench: too few frames"); return; }
        var sorted = Frames.OrderByDescending(f => f).ToList();
        var total = Frames.Sum();
        var avgFps = Frames.Count * 1000.0 / total;
        var low1 = 1000.0 / sorted.Take(Math.Max(1, sorted.Count / 100)).Average();
        var low01 = 1000.0 / sorted.Take(Math.Max(1, sorted.Count / 1000)).Average();
        var hitches = Frames.Count(f => f > 50);
        var cpu = Cpu.Count > 0 ? Median(Cpu) : 0;
        var gpu = Gpu.Count > 0 ? Median(Gpu) : 0;
        Core.Log($"BENCH {_label}: frames={Frames.Count} avg={avgFps:F1}fps 1%low={low1:F1}fps 0.1%low={low01:F1}fps " +
                 $"worst={sorted[0]:F1}ms hitches>50ms={hitches} medCpuMain={cpu:F2}ms medGpu={gpu:F2}ms [{Load.Flags()}]");
        Csv.Append("bench.csv", "utc,label,seconds,frames,avg_fps,low1_fps,low01_fps,worst_ms,hitches50,med_cpu_ms,med_gpu_ms,flags",
            $"{DateTime.UtcNow:o},{_label},{_len:F0},{Frames.Count},{avgFps:F2},{low1:F2},{low01:F2},{sorted[0]:F2},{hitches},{cpu:F3},{gpu:F3},{Load.Flags()}");
    }

    static double Median(List<double> v)
    {
        var s = v.OrderBy(x => x).ToList();
        return s[s.Count / 2];
    }
}
