using System;
using System.Collections.Generic;

namespace Snake.Core;

public sealed class SnakeSegment
{
    public GridPoint Current { get; set; }
    public GridPoint Previous { get; set; }

    public SnakeSegment(GridPoint position)
    {
        Current = position;
        Previous = position;
    }
}

public sealed class SnakeBody
{
    private readonly List<SnakeSegment> _segments = [];
    private int _pendingGrowth;

    public IReadOnlyList<SnakeSegment> Segments => _segments;
    public GridPoint Head => _segments[0].Current;
    public Direction CurrentDirection { get; private set; }

    public void Reset(GridPoint startHead, Direction initialDirection, int initialLength = 3)
    {
        _segments.Clear();
        _pendingGrowth = 0;
        CurrentDirection = initialDirection;

        Direction backDir = initialDirection.Opposite();
        GridPoint cursor = startHead;

        for (int i = 0; i < Math.Max(1, initialLength); i++)
        {
            _segments.Add(new SnakeSegment(cursor));
            cursor = cursor.Offset(backDir);
        }
    }

    public void SetDirection(Direction dir)
    {
        if (dir != CurrentDirection.Opposite())
            CurrentDirection = dir;
    }

    public void Grow(int amount = 1)
    {
        if (amount > 0)
            _pendingGrowth += amount;
    }

    public void Step()
    {
        if (_segments.Count == 0) return;

        // 1. Registra posizioni precedenti per l'interpolazione
        for (int i = 0; i < _segments.Count; i++)
        {
            _segments[i].Previous = _segments[i].Current;
        }

        GridPoint previousTailPos = _segments[^1].Current;

        // 2. Ogni segmento prende la posizione precedente del segmento davanti
        for (int i = _segments.Count - 1; i > 0; i--)
        {
            _segments[i].Current = _segments[i - 1].Current;
        }

        // 3. Sposta la testa
        _segments[0].Current = _segments[0].Current.Offset(CurrentDirection);

        // 4. Applica eventuale crescita in coda
        if (_pendingGrowth > 0)
        {
            var tailSegment = new SnakeSegment(previousTailPos)
            {
                Previous = previousTailPos
            };
            _segments.Add(tailSegment);
            _pendingGrowth--;
        }
    }

    public bool Occupies(GridPoint point, bool ignoreTail = false)
    {
        int limit = ignoreTail ? _segments.Count - 1 : _segments.Count;
        for (int i = 0; i < limit; i++)
        {
            if (_segments[i].Current == point)
                return true;
        }
        return false;
    }

    public bool HasSelfCollision()
    {
        GridPoint head = Head;
        for (int i = 1; i < _segments.Count; i++)
        {
            if (_segments[i].Current == head)
                return true;
        }
        return false;
    }
}