using System.Runtime;

namespace GCMastery.Diagnostics;

public static class GCMonitor
{
    public static void PrintSnapshot(string label)
    {
        Console.WriteLine($"\n=== {label} ===");
        Console.WriteLine($"  Gen 0 collections : {GC.CollectionCount(0)}");
        Console.WriteLine($"  Gen 1 collections : {GC.CollectionCount(1)}");
        Console.WriteLine($"  Gen 2 collections : {GC.CollectionCount(2)}");
        Console.WriteLine($"  Total memory      : {GC.GetTotalMemory(false) / 1024:N0} KB");
        Console.WriteLine($"  GC latency mode   : {GCSettings.LatencyMode}");

        var info = GC.GetGCMemoryInfo();
        Console.WriteLine($"  Heap size         : {info.HeapSizeBytes / 1024:N0} KB");
        Console.WriteLine($"  Fragmented bytes  : {info.FragmentedBytes / 1024:N0} KB");
    }

    public static void PrintObjectGeneration(object obj, string name)
    {
        int gen = GC.GetGeneration(obj);
        Console.WriteLine($"  [{name}] is in Generation {gen}");
    }

    public static void Reset(string label)
    {
        GC.Collect(2, GCCollectionMode.Forced, blocking: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true); // double collect — clears finalizer queue survivors
        Console.WriteLine($"\n[GC Reset before: {label}]");
    }
}