using System;
using System.Numerics;
using Raylib_cs;
using Snake.Core;

namespace Snake.Rendering;

public sealed class SnakeRender
{
    public void Draw(ArenaLayout layout, SnakeBody snake, float alpha, bool isDead)
    {
        var segments = snake.Segments;
        int count = segments.Count;
        if (count == 0) return;

        float baseRadius = layout.CellSize * 0.42f;

        // Disegna da coda verso testa così la testa sta sempre sopra
        for (int i = count - 1; i >= 0; i--)
        {
            var seg = segments[i];
            Vector2 currCenter = layout.InterpolatedCellCenter(seg.Previous, seg.Current, alpha);

            float t = count > 1 ? i / (float)(count - 1) : 0f;
            float radius = i == 0
                ? baseRadius * 1.06f
                : baseRadius * (1f - 0.28f * t);

            Color segColor = isDead
                ? Palette.SnakeDead
                : (i == 0 ? Palette.SnakeHead : LerpColor(Palette.SnakeBodyStart, Palette.SnakeBodyEnd, t));

            // Raccordo continuo con il segmento precedente (più vicino alla testa)
            if (i > 0)
            {
                var prevSeg = segments[i - 1];
                Vector2 nextCenter = layout.InterpolatedCellCenter(prevSeg.Previous, prevSeg.Current, alpha);
                DrawConnector(currCenter, nextCenter, radius * 1.75f, segColor);
            }

            Raylib.DrawCircleV(currCenter, radius, segColor);

            if (i == 0)
            {
                DrawEyes(currCenter, radius, snake.CurrentDirection);
            }
        }
    }

    private static void DrawConnector(Vector2 a, Vector2 b, float thickness, Color color)
    {
        Vector2 delta = b - a;
        float length = delta.Length();
        if (length < 0.01f) return;

        float angleDeg = MathF.Atan2(delta.Y, delta.X) * (180f / MathF.PI);
        Rectangle rect = new(a.X, a.Y, length, thickness);
        Vector2 origin = new(0f, thickness * 0.5f);

        Raylib.DrawRectanglePro(rect, origin, angleDeg, color);
    }

    private static void DrawEyes(Vector2 headCenter, float headRadius, Direction dir)
    {
        Vector2 forward = dir switch
        {
            Direction.Up => new Vector2(0f, -1f),
            Direction.Down => new Vector2(0f, 1f),
            Direction.Left => new Vector2(-1f, 0f),
            Direction.Right => new Vector2(1f, 0f),
            _ => new Vector2(1f, 0f)
        };

        Vector2 right = new(-forward.Y, forward.X);
        float eyeOffsetForward = headRadius * 0.28f;
        float eyeOffsetSide = headRadius * 0.42f;
        float eyeRadius = Math.Max(2f, headRadius * 0.22f);
        float pupilRadius = Math.Max(1.2f, eyeRadius * 0.55f);

        Vector2 leftEye = headCenter + forward * eyeOffsetForward - right * eyeOffsetSide;
        Vector2 rightEye = headCenter + forward * eyeOffsetForward + right * eyeOffsetSide;

        Raylib.DrawCircleV(leftEye, eyeRadius, Palette.TextPrimary);
        Raylib.DrawCircleV(rightEye, eyeRadius, Palette.TextPrimary);

        Raylib.DrawCircleV(leftEye + forward * (eyeRadius * 0.25f), pupilRadius, Palette.Background);
        Raylib.DrawCircleV(rightEye + forward * (eyeRadius * 0.25f), pupilRadius, Palette.Background);
    }

    private static Color LerpColor(Color a, Color b, float t)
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