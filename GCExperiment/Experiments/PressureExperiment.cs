using System.Diagnostics;
using GCMastery.Diagnostics;

namespace GCMastery.Experiments;

public class PressureExperiment
{
    public static void Run()
    {
        Console.WriteLine("\n====== GC PRESSURE EXPERIMENT ======");

        MeasureAllocationPattern("Short-lived small objects (Gen 0 pressure)", () =>
        {
            for (int i = 0; i < 1_000_000; i++)
                _ = new byte[256];
        });

        MeasureAllocationPattern("Long-lived large objects (Gen 2 / LOH pressure)", () =>
        {
            var anchors = new List<byte[]>();
            for (int i = 0; i < 100; i++)
                anchors.Add(new byte[100_000]);
            GC.KeepAlive(anchors);
        });
    }

    private static void MeasureAllocationPattern(string label, Action action)
    {
        GC.Collect(2, GCCollectionMode.Forced, blocking: true);
        GC.WaitForPendingFinalizers();

        // Warm Gen 0 to realistic budget state before measuring
        for (int i = 0; i < 10_000; i++) _ = new byte[256];

        int gen0Before = GC.CollectionCount(0);
        int gen1Before = GC.CollectionCount(1);
        int gen2Before = GC.CollectionCount(2);

        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();

        Console.WriteLine($"\n  [{label}]");
        Console.WriteLine($"    Elapsed   : {sw.ElapsedMilliseconds} ms");
        Console.WriteLine($"    Gen 0 GCs : {GC.CollectionCount(0) - gen0Before}");
        Console.WriteLine($"    Gen 1 GCs : {GC.CollectionCount(1) - gen1Before}");
        Console.WriteLine($"    Gen 2 GCs : {GC.CollectionCount(2) - gen2Before}");
    }
}