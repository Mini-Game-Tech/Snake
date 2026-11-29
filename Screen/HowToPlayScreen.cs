using System;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class HowToPlayScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders _shaders;
    private readonly Action _requestExit;

    public HowToPlayScreen(
        ScreenManager screenManager,
        AudioManager audio,
        Shaders shaders,
        Action requestExit)
    {
        _screenManager = screenManager;
        _audio = audio;
        _shaders = shaders;
        _requestExit = requestExit;
    }

    public void Enter()
    {
    }

    public void Exit()
    {
    }

    public void Update(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.M))
            _audio.ToggleMute();

        if (Raylib.IsKeyPressed(KeyboardKey.Escape) ||
            Raylib.IsKeyPressed(KeyboardKey.Enter) ||
            Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _audio.PlayTurn();
            _screenManager.ChangeScreen(new MenuScreen(_screenManager, _audio, _shaders, _requestExit));
        }
    }

    public void Draw()
    {
        Raylib.ClearBackground(Palette.Background);

        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        const int gridStep = 48;
        for (int x = 0; x < w; x += gridStep)
            Raylib.DrawLine(x, 0, x, h, Palette.GridLine);
        for (int y = 0; y < h; y += gridStep)
            Raylib.DrawLine(0, y, w, y, Palette.GridLine);

        PixelFont.DrawCentered("HOW TO PLAY", cx, (int)(h * 0.14f), 7, Palette.SnakeHead);

        int y0 = (int)(h * 0.28f);
        int gap = 42;

        PixelFont.DrawCentered("MOVE: WASD OR ARROW KEYS", cx, y0, 3, Palette.TextPrimary);
        PixelFont.DrawCentered("EAT FOOD TO GROW AND SCORE", cx, y0 + gap, 3, Palette.Food);
        PixelFont.DrawCentered("AVOID WALLS AND YOUR TAIL", cx, y0 + gap * 2, 3, Palette.SnakeDead);
        PixelFont.DrawCentered("ESC OR P: PAUSE GAME", cx, y0 + gap * 3, 3, Palette.TextPrimary);
        PixelFont.DrawCentered("M: MUTE AUDIO   F1: CRT SHADER", cx, y0 + gap * 4, 3, Palette.TextMuted);

        PixelFont.DrawCentered("> PRESS ENTER OR ESC TO BACK <", cx, (int)(h * 0.78f), 3, Palette.SnakeHead);
    }
}