using UnityEngine.Scripting;

namespace SotfOptifine;

// Snapshot of the engine knobs we may touch, so every change can be undone exactly.
public struct EngineState
{
    public ThreadPriority LoadingPriority;
    public int UploadSlice;
    public int UploadBuffer;
    public bool UploadPersistent;
    public int StreamRenderersPerFrame;
    public GarbageCollector.Mode GcMode;

    public static EngineState Read() => new()
    {
        LoadingPriority = Application.backgroundLoadingPriority,
        UploadSlice = QualitySettings.asyncUploadTimeSlice,
        UploadBuffer = QualitySettings.asyncUploadBufferSize,
        UploadPersistent = QualitySettings.asyncUploadPersistentBuffer,
        StreamRenderersPerFrame = QualitySettings.streamingMipmapsRenderersPerFrame,
        GcMode = GarbageCollector.GCMode,
    };

    public override string ToString() =>
        $"loadPriority={LoadingPriority} uploadSlice={UploadSlice}ms uploadBuffer={UploadBuffer}MB persistent={UploadPersistent} " +
        $"streamRenderers/frame={StreamRenderersPerFrame} gc={GcMode}";
}

public static class Engine
{
    // Everything worth knowing before tuning: logged once per session and by optifine_dump.
    public static void Dump(string why)
    {
        Core.Log($"--- engine ({why}) ---");
        Core.Safe(() => Core.Log(EngineState.Read().ToString()));
        Core.Safe(() => Core.Log($"targetFrameRate={Application.targetFrameRate} vSync={QualitySettings.vSyncCount} " +
                                 $"maxDeltaTime={Time.maximumDeltaTime:F3} fixedDeltaTime={Time.fixedDeltaTime:F4} maxParticleDelta={Time.maximumParticleDeltaTime:F3}"));
        Core.Safe(() => Core.Log($"gc incremental={GarbageCollector.isIncremental} slice={GarbageCollector.incrementalTimeSliceNanoseconds / 1_000_000.0:F2}ms"));
        Core.Safe(() => Core.Log($"streaming active={QualitySettings.streamingMipmapsActive} budget={QualitySettings.streamingMipmapsMemoryBudget:F0}MB " +
                                 $"maxReduction={QualitySettings.streamingMipmapsMaxLevelReduction} maxIO={QualitySettings.streamingMipmapsMaxFileIORequests} " +
                                 $"desired={Texture.desiredTextureMemory / 1048576}MB current={Texture.currentTextureMemory / 1048576}MB total={Texture.totalTextureMemory / 1048576}MB"));
        Core.Safe(() => Core.Log($"physics autoSync={Physics.autoSyncTransforms} reuseCallbacks={Physics.reuseCollisionCallbacks} " +
                                 $"simMode={Physics.simulationMode} solverIters={Physics.defaultSolverIterations}/{Physics.defaultSolverVelocityIterations}"));
        Core.Safe(() => Core.Log($"jobs workers={Unity.Jobs.LowLevel.Unsafe.JobsUtility.JobWorkerCount}/{Unity.Jobs.LowLevel.Unsafe.JobsUtility.JobWorkerMaximumCount} " +
                                 $"cpus={SystemInfo.processorCount} frameTiming={FrameTimingManager.IsFeatureEnabled()}"));
        Core.Safe(() => Core.Log($"mod GC latency={System.Runtime.GCSettings.LatencyMode} server={System.Runtime.GCSettings.IsServerGC}"));
    }
}
