using GCMastery.Diagnostics;
using GCMastery.Experiments;
using GCMastery.Pooling;

Console.WriteLine("=== .NET GC EXPERIMENTS ===");

// 1. Observe generation promotion
GenerationExperiment.Run();

// 2. Observe LOH placement and compaction
LOHExperiment.Run();

// 3. Observe LOH fragmentation
FragmentationExperiment.Run();

// 4. Measure GC pressure differences
PressureExperiment.Run();

// 5. Pool pattern to mitigate LOH pressure
Console.WriteLine("\n====== POOL PATTERN ======");
var pool = new LargeObjectPool(100_000);

var buf1 = pool.Rent();
var buf2 = pool.Rent();
Console.WriteLine($"  Rented 2 buffers. Total created: {pool.TotalCreated}");

pool.Return(buf1);
pool.Return(buf2);
Console.WriteLine($"  Returned 2. Pooled: {pool.PooledCount}");

var buf3 = pool.Rent(); // reuses — no new LOH alloc
Console.WriteLine($"  Rented again. Total created: {pool.TotalCreated} (should still be 2)");

GCMonitor.PrintSnapshot("Final");