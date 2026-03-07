# GCExperiment

A hands-on experiment suite for exploring .NET Garbage Collector behavior — covering SOH vs LOH, generation promotions, fragmentation, and allocation pressure. Designed to give you direct, observable insight into how object size, allocation patterns, and long-lived references affect GC activity.

---

## Runtime & Language

| Property | Value |
|---|---|
| Target Framework | .NET 10 |
| Language | C# 14 |
| Platform | **x64 only** (required for realistic LOH thresholds and alignment) |

---

## Prerequisites

- Visual Studio 2026 **or** .NET SDK with .NET 10 support
- **64-bit runtime** — required for correct LOH behavior

**Visual Studio setup:**
- `Project Properties > Build > Platform target` → `x64`
- Disable **Prefer 32-bit** if enabled
- Optionally set `x64` via **Configuration Manager**

---

## Build & Run

```bash
dotnet run --project GCExperiment
```

**Visual Studio:** Set `GCExperiment` as the startup project, confirm platform = `x64` (for expected LOH behavior), then build and run.

---

## Project Structure

### Experiments — `GCExperiment/Experiments`

| Experiment | What It Shows |
|---|---|
| `LOHExperiment` | LOH threshold, compaction, and how array header/alignment affects heap placement |
| `GenerationExperiment` | Object promotion: Gen0 → Gen1 → Gen2 |
| `PressureExperiment` | Short-lived small allocations vs long-lived large allocations — collection count comparison |
| `FragmentationExperiment` | LOH fragmentation from alternating large allocations and its allocation consequences |

### Diagnostics — `GCMastery.Diagnostics.GCMonitor`

| Method | Description |
|---|---|
| `PrintSnapshot(string label)` | Prints collection counts, total managed memory, and `GCMemoryInfo` |
| `PrintObjectGeneration(object obj, string name)` | Prints `GC.GetGeneration(obj)` |
| `Reset(string label)` | Forces full collections to start from a clean state |

### GC Helpers — `GCExperiment.GCInfo`

| Method | Description |
|---|---|
| `GetCurrentState(bool forceFullCollectionFirst)` | Snapshot: total memory, collection counts, `GCMemoryInfo`, server GC flag, latency mode |
| `GetGeneration(object obj)` | Wrapper for `GC.GetGeneration` |
| `EstimateSizeByFactory<T>(Func<T> factory, int sampleCount)` | Estimates per-instance allocation size |
| `GetSizeOfValueType<T>()` | Uses `Marshal.SizeOf<T>()` for structs |

### Pooling — `GCMastery.Pooling.LargeObjectPool`

A simple LOH buffer pool demonstrating reuse to reduce LOH churn. Educational — for production prefer `ArrayPool<T>` (`System.Buffers`).

---

## Running All Experiments

```csharp
using GCMastery.Experiments;

internal class Runner
{
    private static void Main(string[] args)
    {
        GenerationExperiment.Run();
        LOHExperiment.Run();
        FragmentationExperiment.Run();
        PressureExperiment.Run();

        Console.WriteLine("\nAll experiments finished. Press Enter to exit.");
        Console.ReadLine();
    }
}
```

> Drop this into a separate `Runner.cs` — no need to replace `Program.cs`.

---

## Experiment Details

### LOHExperiment

Arrays ≥ LOH threshold (~85,000 bytes nominal) go directly to LOH (Gen2).

**Why `byte[84_999]` lands on the LOH:**

```
24 bytes  (array header)
+ 84,999 bytes (payload)
= 85,023 → aligned to 85,024 → ≥ LOH threshold
```

**Size estimation helpers:**
- `GCInfo.ApproxArraySizeInBytes`
- `GCInfo.EstimateSizeByFactory`

**Forcing LOH compaction:**

```csharp
GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
GC.Collect(2, GCCollectionMode.Forced, blocking: true);
```

---

### GenerationExperiment

Demonstrates promotion logic through generations. Use `GC.KeepAlive` to prevent premature collection during observation.

**Generation meanings:**

| `GC.GetGeneration(obj)` | Interpretation |
|---|---|
| `0` | Recently allocated, ephemeral |
| `1` | Promoted once — survived Gen0 |
| `2` | Long-lived **or** LOH (≥ LOH threshold → Gen2 immediately) |

---

### PressureExperiment

Compares:
- **Short-lived small objects** → frequent Gen0 collections
- **Long-lived large objects** → Gen2/LOH pressure

Vary sample sizes to observe differences in GC counts and timing.

---

### FragmentationExperiment

Alternating large allocations leave holes in the LOH that cannot accommodate subsequent allocations — demonstrating why LOH compaction or buffer reuse matters.

---

## Practical Tips

**Warm up before measuring:**

```csharp
// Force a clean baseline
GC.Collect(2, GCCollectionMode.Forced, blocking: true);
GC.WaitForPendingFinalizers();
GC.Collect(2, GCCollectionMode.Forced, blocking: true);
```

- Run experiments **single-threaded** for reproducibility.
- Use `GC.GetAllocatedBytesForCurrentThread()` for per-instance allocation measurement.
- Always use **x64** builds for LOH experiments — header size and alignment differ on x86.

---

## FAQs

**Q: Why does `byte[84_999]` go to the LOH?**  
A: The GC measures the full object: header + payload + alignment = 85,024 bytes, which meets the LOH threshold.

**Q: Why am I seeing Gen2 collections for small allocations?**  
A: Objects survived multiple collections, or a forced full collection was triggered. Call `GCMonitor.Reset()` to start from a clean state.

**Q: How do I force LOH compaction?**  
A: Set `GCSettings.LargeObjectHeapCompactionMode = CompactOnce` then trigger a Gen2 collection.

---

## Contributing & Extending

- Add experiments under `GCExperiment/Experiments`.
- Prefer **deterministic experiments** — warm-up and force collections before measuring.
- Return structured results (e.g., JSON) from measurement experiments to enable charting.
