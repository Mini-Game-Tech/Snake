using System;

namespace Snake.Core;

public sealed class Grid
{
    public int Width { get; }
    public int Height { get; }
    public int TotalCells => Width * Height;

    public Grid(int width, int height)
    {
        if (width < 4 || height < 4)
            throw new ArgumentOutOfRangeException("La griglia deve essere almeno 4x4.");

        Width = width;
        Height = height;
    }

    public bool IsInside(GridPoint point) =>
        point.X >= 0 && point.X < Width &&
        point.Y >= 0 && point.Y < Height;
}