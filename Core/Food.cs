using System;
using System.Collections.Generic;

namespace Snake.Core;

public sealed class Food
{
    private readonly List<GridPoint> _freeCells = [];
    private readonly Random _rng = new();

    public GridPoint Position { get; private set; }

    public bool Respawn(Grid grid, SnakeBody snake)
    {
        _freeCells.Clear();

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                var candidate = new GridPoint(x, y);
                if (!snake.Occupies(candidate))
                    _freeCells.Add(candidate);
            }
        }

        if (_freeCells.Count == 0)
            return false;

        int index = _rng.Next(_freeCells.Count);
        Position = _freeCells[index];
        return true;
    }
}