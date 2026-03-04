using GCMastery.Diagnostics;

namespace GCMastery.Experiments;

public class GenerationExperiment
{
    // Kept alive intentionally — prevents GC collection
    private static object? _longLivedRef;

    public static void Run()
    {
        Console.WriteLine("\n====== GENERATION PROMOTION EXPERIMENT ======");

        // Step 1: allocate a small object — lands in Gen 0
        var obj = new byte[1024]; // 1 KB — well under LOH threshold
        GCMonitor.PrintObjectGeneration(obj, "After alloc (expect Gen 0)");

        // Step 2: survive one GC → promoted to Gen 1
        GC.Collect(0, GCCollectionMode.Forced, blocking: true);
        GCMonitor.PrintObjectGeneration(obj, "After Gen 0 GC (expect Gen 1)");

        // Step 3: survive another GC → promoted to Gen 2
        GC.Collect(1, GCCollectionMode.Forced, blocking: true);
        GCMonitor.PrintObjectGeneration(obj, "After Gen 1 GC (expect Gen 2)");

        // Step 4: hold long-term reference — stays in Gen 2
        _longLivedRef = obj;
        GC.Collect(2, GCCollectionMode.Forced, blocking: true);
        GCMonitor.PrintObjectGeneration(obj, "After Gen 2 GC (still Gen 2)");

        GCMonitor.PrintSnapshot("Generations");
    }
}