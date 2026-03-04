using GCMastery.Diagnostics;
using System.Runtime;

namespace GCMastery.Experiments;

public class LOHExperiment
{
    // LOH threshold: 85,000 bytes
    private const int LohThreshold = 84_976; // 24 + 84,976 = 85,000 → LOH. 24 bit is the header size in x64 system

    public static void Run()
    {
        //FindExactLohBoundary();
        Console.WriteLine("\n====== LOH EXPERIMENT ======");

        // Small object → SOH → Gen 0
        var smallObj = new byte[84_975];
        GCMonitor.PrintObjectGeneration(smallObj, "84,999 (with header) bytes (SOH, expect Gen 0)");

        // Large object → LOH → immediately Gen 2
        var largeObj = new byte[LohThreshold];
        GCMonitor.PrintObjectGeneration(largeObj, "85,000 (with header) bytes (LOH, expect Gen 2)");

        var veryLarge = new byte[1_000_000]; // 1 MB
        GCMonitor.PrintObjectGeneration(veryLarge, "1,000,000 bytes (LOH, expect Gen 2)");

        GCMonitor.PrintSnapshot("LOH");


        // Keep alive so GC doesn't collect before we measure
        GC.KeepAlive(smallObj);
        GC.KeepAlive(largeObj);
        GC.KeepAlive(veryLarge);
    }

    public static void FindExactLohBoundary()
    {
        Console.WriteLine("\n====== LOH BOUNDARY PROBE ======");

        var previousMode = GCSettings.LatencyMode;
        GCSettings.LatencyMode = GCLatencyMode.Batch;

        try
        {
            GC.Collect(2, GCCollectionMode.Forced, blocking: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(2, GCCollectionMode.Forced, blocking: true);

            // Probe around the boundary in steps of 1
            for (int size = 84_960; size <= 84_990; size++)
            {
                var arr = new byte[size];
                int gen = GC.GetGeneration(arr);
                GC.KeepAlive(arr);

                string marker = gen == 0 ? "SOH" : "LOH ← boundary here";
                Console.WriteLine($"  new byte[{size,6}] → Gen {gen} ({marker})");
            }
        }
        finally
        {
            GCSettings.LatencyMode = previousMode;
        }
    }
}