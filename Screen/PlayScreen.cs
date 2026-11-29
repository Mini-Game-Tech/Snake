using System.Numerics;
using Raylib_cs;
using Snake.Core;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class PlayScreen : IScreen
{
    private readonly Game _game = new(width: 20, height: 20, initialTickInterval: 0.13f);

    public void Enter()
    {
        _game.Reset();
    }

    public void Exit()
    {
    }

    public void Update(float dt)
    {
        if (IsRestartRequested())
        {
            _game.Reset();
            return;
        }

        _game.Update(dt);
    }

    public void Draw()
    {
        Raylib.ClearBackground(Palette.Background);

        int screenW = Raylib.GetScreenWidth();
        int screenH = Raylib.GetScreenHeight();

        const int margin = 64;
        int availW = Math.Max(100, screenW - margin * 2);
        int availH = Math.Max(100, screenH - margin * 2);
        int cellSize = Math.Max(8, Math.Min(availW / _game.Grid.Width, availH / _game.Grid.Height));

        int arenaW = cellSize * _game.Grid.Width;
        int arenaH = cellSize * _game.Grid.Height;
        int originX = (screenW - arenaW) / 2;
        int originY = (screenH - arenaH) / 2;

        // Sfondo e griglia arena
        Raylib.DrawRectangle(originX, originY, arenaW, arenaH, Palette.ArenaBg);

        for (int x = 1; x < _game.Grid.Width; x++)
        {
            int px = originX + x * cellSize;
            Raylib.DrawLine(px, originY, px, originY + arenaH, Palette.GridLine);
        }
        for (int y = 1; y < _game.Grid.Height; y++)
        {
            int py = originY + y * cellSize;
            Raylib.DrawLine(originX, py, originX + arenaW, py, Palette.GridLine);
        }

        Raylib.DrawRectangleLines(originX, originY, arenaW, arenaH, Palette.ArenaBorder);

        // Cibo
        Vector2 foodCenter = new(
            originX + (_game.Food.Position.X + 0.5f) * cellSize,
            originY + (_game.Food.Position.Y + 0.5f) * cellSize
        );
        Raylib.DrawCircleV(foodCenter, cellSize * 0.58f, Palette.FoodGlow);
        Raylib.DrawCircleV(foodCenter, cellSize * 0.36f, Palette.Food);

        // Serpente interpolato
        float alpha = _game.MoveAlpha;
        var segments = _game.Snake.Segments;

        for (int i = segments.Count - 1; i >= 0; i--)
        {
            var seg = segments[i];
            float interpX = seg.Previous.X + (seg.Current.X - seg.Previous.X) * alpha;
            float interpY = seg.Previous.Y + (seg.Current.Y - seg.Previous.Y) * alpha;

            Vector2 center = new(
                originX + (interpX + 0.5f) * cellSize,
                originY + (interpY + 0.5f) * cellSize
            );

            Color color = _game.State == GameState.GameOver
                ? Palette.SnakeDead
                : (i == 0 ? Palette.SnakeHead : ColorLerp(Palette.SnakeBodyStart, Palette.SnakeBodyEnd, i / (float)Math.Max(1, segments.Count - 1)));

            float radius = i == 0 ? cellSize * 0.44f : cellSize * 0.38f;
            Raylib.DrawCircleV(center, radius, color);
        }

        // HUD minimale
        Raylib.DrawText($"SCORE: {_game.Score}", originX, originY - 36, 24, Palette.TextPrimary);
        Raylib.DrawText($"BEST: {_game.BestScore}", originX + arenaW - 150, originY - 36, 24, Palette.TextMuted);

        if (_game.State == GameState.GameOver)
        {
            const string msg = "GAME OVER - Premi R o INVIO per riprovare";
            int textW = Raylib.MeasureText(msg, 24);
            Raylib.DrawText(msg, (screenW - textW) / 2, originY + arenaH + 16, 24, Palette.SnakeDead);
        }
    }

    private static bool IsRestartRequested() =>
        Raylib.IsKeyPressed(KeyboardKey.R) || Raylib.IsKeyPressed(KeyboardKey.Enter);

    private static Color ColorLerp(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return new Color(
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t),
            (byte)(a.A + (b.A - a.A) * t)
        );
    }
}