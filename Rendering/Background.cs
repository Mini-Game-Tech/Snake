using System;
using System.Numerics;
using Raylib_cs;
using Snake.Core;

namespace Snake.Rendering;

public readonly record struct ArenaLayout(Rectangle Bounds, int CellSize, Vector2 Origin)
{
    public Vector2 CellCenter(GridPoint gridPos) => new(
        Origin.X + (gridPos.X + 0.5f) * CellSize,
        Origin.Y + (gridPos.Y + 0.5f) * CellSize
    );

    public Vector2 InterpolatedCellCenter(GridPoint prev, GridPoint curr, float alpha)
    {
        float x = prev.X + (curr.X - prev.X) * alpha;
        float y = prev.Y + (curr.Y - prev.Y) * alpha;
        return new Vector2(
            Origin.X + (x + 0.5f) * CellSize,
            Origin.Y + (y + 0.5f) * CellSize
        );
    }
}

public sealed class Background
{
    public ArenaLayout ComputeLayout(int screenW, int screenH, Grid grid, int topHudReserve = 80, int sideMargin = 48)
    {
        int availW = Math.Max(120, screenW - sideMargin * 2);
        int availH = Math.Max(120, screenH - topHudReserve - sideMargin);

        int cellSize = Math.Max(10, Math.Min(availW / grid.Width, availH / grid.Height));
        int arenaW = cellSize * grid.Width;
        int arenaH = cellSize * grid.Height;

        int originX = (screenW - arenaW) / 2;
        int originY = topHudReserve + (availH - arenaH) / 2;

        return new ArenaLayout(
            Bounds: new Rectangle(originX, originY, arenaW, arenaH),
            CellSize: cellSize,
            Origin: new Vector2(originX, originY)
        );
    }

    public void Draw(ArenaLayout layout, Grid grid)
    {
        Raylib.ClearBackground(Palette.Background);

        // Sfondo dell'arena
        Raylib.DrawRectangleRec(layout.Bounds, Palette.ArenaBg);

        // Griglia interna
        int x0 = (int)layout.Bounds.X;
        int y0 = (int)layout.Bounds.Y;
        int x1 = x0 + (int)layout.Bounds.Width;
        int y1 = y0 + (int)layout.Bounds.Height;

        for (int x = 1; x < grid.Width; x++)
        {
            int px = x0 + x * layout.CellSize;
            Raylib.DrawLine(px, y0, px, y1, Palette.GridLine);
        }

        for (int y = 1; y < grid.Height; y++)
        {
            int py = y0 + y * layout.CellSize;
            Raylib.DrawLine(x0, py, x1, py, Palette.GridLine);
        }

        // Bordo arena
        Raylib.DrawRectangleLinesEx(layout.Bounds, 2f, Palette.ArenaBorder);
    }
}