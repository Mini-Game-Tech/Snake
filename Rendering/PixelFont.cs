using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Snake.Rendering;

public static class PixelFont
{
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 7;
    private const int LetterSpacing = 1;

    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['A'] = ["01110", "10001", "10001", "11111", "10001", "10001", "10001"],
        ['B'] = ["11110", "10001", "10001", "11110", "10001", "10001", "11110"],
        ['C'] = ["01111", "10000", "10000", "10000", "10000", "10000", "01111"],
        ['D'] = ["11110", "10001", "10001", "10001", "10001", "10001", "11110"],
        ['E'] = ["11111", "10000", "10000", "11110", "10000", "10000", "11111"],
        ['F'] = ["11111", "10000", "10000", "11110", "10000", "10000", "10000"],
        ['G'] = ["01111", "10000", "10000", "10111", "10001", "10001", "01111"],
        ['H'] = ["10001", "10001", "10001", "11111", "10001", "10001", "10001"],
        ['I'] = ["11111", "00100", "00100", "00100", "00100", "00100", "11111"],
        ['J'] = ["00111", "00010", "00010", "00010", "10010", "10010", "01100"],
        ['K'] = ["10001", "10010", "10100", "11000", "10100", "10010", "10001"],
        ['L'] = ["10000", "10000", "10000", "10000", "10000", "10000", "11111"],
        ['M'] = ["10001", "11011", "10101", "10101", "10001", "10001", "10001"],
        ['N'] = ["10001", "11001", "10101", "10011", "10001", "10001", "10001"],
        ['O'] = ["01110", "10001", "10001", "10001", "10001", "10001", "01110"],
        ['P'] = ["11110", "10001", "10001", "11110", "10000", "10000", "10000"],
        ['Q'] = ["01110", "10001", "10001", "10001", "10101", "10010", "01101"],
        ['R'] = ["11110", "10001", "10001", "11110", "10100", "10010", "10001"],
        ['S'] = ["01111", "10000", "10000", "01110", "00001", "00001", "11110"],
        ['T'] = ["11111", "00100", "00100", "00100", "00100", "00100", "00100"],
        ['U'] = ["10001", "10001", "10001", "10001", "10001", "10001", "01110"],
        ['V'] = ["10001", "10001", "10001", "10001", "10001", "01010", "00100"],
        ['W'] = ["10001", "10001", "10001", "10101", "10101", "11011", "10001"],
        ['X'] = ["10001", "10001", "01010", "00100", "01010", "10001", "10001"],
        ['Y'] = ["10001", "10001", "01010", "00100", "00100", "00100", "00100"],
        ['Z'] = ["11111", "00001", "00010", "00100", "01000", "10000", "11111"],

        ['0'] = ["01110", "10011", "10101", "10101", "11001", "10001", "01110"],
        ['1'] = ["00100", "01100", "00100", "00100", "00100", "00100", "01110"],
        ['2'] = ["01110", "10001", "00001", "00110", "01000", "10000", "11111"],
        ['3'] = ["11110", "00001", "00001", "01110", "00001", "00001", "11110"],
        ['4'] = ["00010", "00110", "01010", "10010", "11111", "00010", "00010"],
        ['5'] = ["11111", "10000", "11110", "00001", "00001", "10001", "01110"],
        ['6'] = ["01110", "10000", "10000", "11110", "10001", "10001", "01110"],
        ['7'] = ["11111", "00001", "00010", "00100", "01000", "01000", "01000"],
        ['8'] = ["01110", "10001", "10001", "01110", "10001", "10001", "01110"],
        ['9'] = ["01110", "10001", "10001", "01111", "00001", "00001", "01110"],

        [':'] = ["00000", "00100", "00100", "00000", "00100", "00100", "00000"],
        ['-'] = ["00000", "00000", "00000", "11111", "00000", "00000", "00000"],
        ['/'] = ["00001", "00010", "00010", "00100", "01000", "01000", "10000"],
        ['!'] = ["00100", "00100", "00100", "00100", "00100", "00000", "00100"],
        ['.'] = ["00000", "00000", "00000", "00000", "00000", "00100", "00100"],
        [','] = ["00000", "00000", "00000", "00000", "00100", "00100", "01000"],
        ['['] = ["01110", "01000", "01000", "01000", "01000", "01000", "01110"],
        [']'] = ["01110", "00010", "00010", "00010", "00010", "00010", "01110"],
        ['>'] = ["10000", "01000", "00100", "00010", "00100", "01000", "10000"],
        ['<'] = ["00001", "00010", "00100", "01000", "00100", "00010", "00001"],
        [' '] = ["00000", "00000", "00000", "00000", "00000", "00000", "00000"]
    };

    public static int MeasureWidth(string text, int pixelSize)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        int totalCols = text.Length * GlyphWidth + (text.Length - 1) * LetterSpacing;
        return totalCols * pixelSize;
    }

    public static int MeasureHeight(int pixelSize) => GlyphHeight * pixelSize;

    public static void Draw(string text, int x, int y, int pixelSize, Color color, bool withShadow = true)
    {
        if (string.IsNullOrEmpty(text)) return;

        string upper = text.ToUpperInvariant();
        if (withShadow)
        {
            int shadowOffset = Math.Max(1, pixelSize / 2);
            DrawInternal(upper, x + shadowOffset, y + shadowOffset, pixelSize, new Color(0, 0, 0, 140));
        }

        DrawInternal(upper, x, y, pixelSize, color);
    }

    public static void DrawCentered(string text, int centerX, int y, int pixelSize, Color color, bool withShadow = true)
    {
        int w = MeasureWidth(text, pixelSize);
        Draw(text, centerX - w / 2, y, pixelSize, color, withShadow);
    }

    public static void DrawRightAligned(string text, int rightX, int y, int pixelSize, Color color, bool withShadow = true)
    {
        int w = MeasureWidth(text, pixelSize);
        Draw(text, rightX - w, y, pixelSize, color, withShadow);
    }

    private static void DrawInternal(string text, int startX, int startY, int pixelSize, Color color)
    {
        int cursorX = startX;
        int stepX = (GlyphWidth + LetterSpacing) * pixelSize;

        for (int idx = 0; idx < text.Length; idx++)
        {
            char c = text[idx];
            if (!Glyphs.TryGetValue(c, out var rows))
                rows = Glyphs[' '];

            for (int row = 0; row < GlyphHeight; row++)
            {
                string line = rows[row];
                for (int col = 0; col < GlyphWidth; col++)
                {
                    if (line[col] == '1')
                    {
                        Raylib.DrawRectangle(
                            cursorX + col * pixelSize,
                            startY + row * pixelSize,
                            pixelSize,
                            pixelSize,
                            color
                        );
                    }
                }
            }

            cursorX += stepX;
        }
    }
}