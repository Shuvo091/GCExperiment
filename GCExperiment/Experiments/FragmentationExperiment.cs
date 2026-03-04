using GCMastery.Diagnostics;

namespace GCMastery.Experiments;

public class FragmentationExperiment
{
    public static void Run()
    {
        Console.WriteLine("\n====== LOH FRAGMENTATION EXPERIMENT ======");

        GCMonitor.PrintSnapshot("Before fragmentation");

        // Allocate alternating sizes — free every other one
        // This creates gaps the GC can't fill with different-sized future allocs
        var anchors = new List<byte[]>();

        for (int i = 0; i < 20; i++)
        {
            anchors.Add(new byte[100_000]); // 100 KB each → LOH
            anchors.Add(new byte[200_000]); // 200 KB each → LOH
        }

        GCMonitor.PrintSnapshot("After 40 LOH allocations");

        // Release every 200 KB block — leaves holes that 100 KB won't fill
        for (int i = 1; i < anchors.Count; i += 2)
            anchors[i] = null!;

        GC.Collect(2, GCCollectionMode.Forced, blocking: true);
        GCMonitor.PrintSnapshot("After freeing alternating blocks (fragmented)");

        // Now try to allocate a 250 KB block — might not fit in freed gaps
        var bigAlloc = new byte[250_000];
        GCMonitor.PrintObjectGeneration(bigAlloc, "250 KB alloc after fragmentation");

        GCMonitor.PrintSnapshot("After post-frag alloc");

        GC.KeepAlive(anchors);
        GC.KeepAlive(bigAlloc);
    }
}