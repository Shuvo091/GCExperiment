using System.Collections.Concurrent;

namespace GCMastery.Pooling;

/// <summary>
/// Reuses large byte arrays to avoid repeated LOH allocations and GC pressure.
/// Use this in place of new byte[size] for buffers ≥ 85KB.
/// </summary>
public sealed class LargeObjectPool
{
    private readonly ConcurrentBag<byte[]> _pool = new();
    private readonly int _bufferSize;
    private int _totalCreated;

    public LargeObjectPool(int bufferSize)
    {
        if (bufferSize < 85_000)
            throw new ArgumentException("Pool is for LOH objects only (≥ 85,000 bytes).");

        _bufferSize = bufferSize;
    }

    public byte[] Rent()
    {
        if (_pool.TryTake(out var buffer))
            return buffer;

        Interlocked.Increment(ref _totalCreated);
        return new byte[_bufferSize];
    }

    public void Return(byte[] buffer)
    {
        if (buffer.Length != _bufferSize)
            throw new ArgumentException("Buffer size mismatch.");

        Array.Clear(buffer, 0, buffer.Length); // security: clear before reuse
        _pool.Add(buffer);
    }

    public int TotalCreated => _totalCreated;
    public int PooledCount => _pool.Count;

    // Prefer ArrayPool<T> from System.Buffers for production — this is for learning
}