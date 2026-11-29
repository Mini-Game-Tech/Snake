using Raylib_cs;

namespace Snake.Rendering;

public static class Palette
{
    public static readonly Color Background = new(14, 17, 24, 255);
    public static readonly Color ArenaBg = new(22, 27, 38, 255);
    public static readonly Color GridLine = new(34, 41, 56, 255);
    public static readonly Color ArenaBorder = new(68, 82, 110, 255);

    public static readonly Color SnakeHead = new(74, 222, 128, 255);
    public static readonly Color SnakeBodyStart = new(34, 197, 94, 255);
    public static readonly Color SnakeBodyEnd = new(21, 128, 61, 255);
    public static readonly Color SnakeDead = new(248, 113, 113, 255);

    public static readonly Color Food = new(251, 113, 133, 255);
    public static readonly Color FoodGlow = new(251, 113, 133, 60);

    public static readonly Color TextPrimary = new(241, 245, 249, 255);
    public static readonly Color TextMuted = new(148, 163, 184, 255);
}