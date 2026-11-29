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
        bool isMuted,
        out ArenaLayout layout)
    {
        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();

        layout = _background.ComputeLayout(w, h, game.Grid);

        layout = layout with
        {
            Origin = layout.Origin + shake.CurrentOffset,
            Bounds = new Rectangle(
                layout.Bounds.X + shake.CurrentOffset.X,
                layout.Bounds.Y + shake.CurrentOffset.Y,
                layout.Bounds.Width,
                layout.Bounds.Height
            )
        };

        _background.Draw(layout, game.Grid);
        DrawFood(layout, game.Food);
        _snakeRender.Draw(layout, game.Snake, game.MoveAlpha, game.State == GameState.GameOver);
        particles.Draw();

        DrawHud(game, layout, w, isMuted);
    }

    private void DrawFood(ArenaLayout layout, Food food)
    {
        Vector2 center = layout.CellCenter(food.Position);
        float pulse = 1f + 0.12f * MathF.Sin(_pulseTime);

        Raylib.DrawCircleV(center, layout.CellSize * 0.56f * pulse, Palette.FoodGlow);
        Raylib.DrawCircleV(center, layout.CellSize * 0.35f * pulse, Palette.Food);
    }

    private static void DrawHud(Game game, ArenaLayout layout, int screenW, bool isMuted)
    {
        int hudY = Math.Max(22, (int)layout.Bounds.Y - 38);
        int leftX = (int)layout.Bounds.X;
        int rightX = (int)(layout.Bounds.X + layout.Bounds.Width);

        PixelFont.Draw($"SCORE {game.Score}", leftX, hudY, 3, Palette.TextPrimary);
        PixelFont.DrawRightAligned($"BEST {game.BestScore}", rightX, hudY, 3, Palette.TextMuted);

        int footerY = (int)(layout.Bounds.Y + layout.Bounds.Height) + 16;
        string statusHint = isMuted ? "[ESC] PAUSE   [M] AUDIO OFF   [F1] CRT" : "[ESC] PAUSE   [M] AUDIO ON   [F1] CRT";
        PixelFont.DrawCentered(statusHint, screenW / 2, footerY, 2, Palette.TextMuted);
    }
}