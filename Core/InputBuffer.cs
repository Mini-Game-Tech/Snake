using System.Collections.Generic;

namespace Snake.Core;

public sealed class InputBuffer
{
    public const int DefaultCapacity = 2;

    private readonly Queue<Direction> _queue = new(DefaultCapacity);
    private readonly int _capacity;

    public InputBuffer(int capacity = DefaultCapacity)
    {
        _capacity = capacity < 1 ? 1 : capacity;
    }

    public void Clear() => _queue.Clear();

    public void Enqueue(Direction newDir, Direction activeOrLastPlannedDir)
    {
        Direction referenceDir = _queue.Count > 0 ? GetLastQueued() : activeOrLastPlannedDir;

        if (newDir == referenceDir || newDir == referenceDir.Opposite())
            return;

        if (_queue.Count < _capacity)
            _queue.Enqueue(newDir);
    }

    public bool TryDequeue(out Direction dir)
    {
        if (_queue.Count > 0)
        {
            dir = _queue.Dequeue();
            return true;
        }

        dir = default;
        return false;
    }

    private Direction GetLastQueued()
    {
        Direction last = default;
        foreach (var item in _queue)
            last = item;
        return last;
    }
}