using System;
using System.Numerics;
using Raylib_cs;
using Snake.Core;

namespace Snake.Rendering;

public sealed class Render
{
    private readonly Background _background = new();
    private readonly SnakeRender _snakeRender = new();
    private float _pulseTime;

    public void Update(float dt)
    {
        _pulseTime += dt * 5f;
    }

    public void DrawFrame(
        Game game,
        ParticleSystem particles,
        ScreenShake shake,
        out ArenaLayout layout)
    {
        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();

        layout = _background.ComputeLayout(w, h, game.Grid);

        // Applica screen shake solo all'arena e al mondo di gioco
        layout = layout with { Origin = layout.Origin + shake.CurrentOffset, Bounds = new Rectangle(
            layout.Bounds.X + shake.CurrentOffset.X,
            layout.Bounds.Y + shake.CurrentOffset.Y,
            layout.Bounds.Width,
            layout.Bounds.Height
        )};

        _background.Draw(layout, game.Grid);
        DrawFood(layout, game.Food);
        _snakeRender.Draw(layout, game.Snake, game.MoveAlpha, game.State == GameState.GameOver);
        particles.Draw();

        DrawHud(game, layout, w);
    }

    private void DrawFood(ArenaLayout layout, Food food)
    {
        Vector2 center = layout.CellCenter(food.Position);
        float pulse = 1f + 0.12f * MathF.Sin(_pulseTime);

        Raylib.DrawCircleV(center, layout.CellSize * 0.56f * pulse, Palette.FoodGlow);
        Raylib.DrawCircleV(center, layout.CellSize * 0.35f * pulse, Palette.Food);
    }

    private static void DrawHud(Game game, ArenaLayout layout, int screenW)
    {
        int hudY = Math.Max(18, (int)layout.Bounds.Y - 40);
        int leftX = (int)layout.Bounds.X;
        int rightX = (int)(layout.Bounds.X + layout.Bounds.Width);

        Raylib.DrawText($"SCORE  {game.Score}", leftX, hudY, 24, Palette.TextPrimary);

        string bestText = $"BEST  {game.BestScore}";
        int bestW = Raylib.MeasureText(bestText, 24);
        Raylib.DrawText(bestText, rightX - bestW, hudY, 24, Palette.TextMuted);

        if (game.State == GameState.GameOver)
        {
            const string msg = "GAME OVER  ·  Premi R o INVIO per riprovare";
            int msgW = Raylib.MeasureText(msg, 22);
            Raylib.DrawText(msg, (screenW - msgW) / 2, (int)(layout.Bounds.Y + layout.Bounds.Height) + 14, 22, Palette.SnakeDead);
        }
        else if (game.State == GameState.Victory)
        {
            const string msg = "ARENA COMPLETATA!  ·  Premi R o INVIO";
            int msgW = Raylib.MeasureText(msg, 22);
            Raylib.DrawText(msg, (screenW - msgW) / 2, (int)(layout.Bounds.Y + layout.Bounds.Height) + 14, 22, Palette.SnakeHead);
        }
    }
}