using System;
using System.Numerics;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class PauseScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly PlayScreen? _pausedScreen;
    private readonly float _initialTickInterval;

    private readonly (string Label, float TickInterval)[] _difficulties =
    [
        ("CHILL", 0.16f),
        ("ARCADE", 0.125f),
        ("TURBO", 0.085f)
    ];

    private int _selectedDifficulty = 1;
    private float _animTime;

    public PauseScreen(ScreenManager screenManager, AudioManager audio, PlayScreen pausedScreen, float initialTickInterval)
        : this(screenManager, audio)
    {
        _pausedScreen = pausedScreen;
        _initialTickInterval = initialTickInterval;
    }

    private PauseScreen(ScreenManager screenManager, AudioManager audio)
    {
        _screenManager = screenManager;
        _audio = audio;
    }

    public void Enter() => _animTime = 0f;
    public void Exit() { }

    public void Update(float dt)
    {
        _animTime += dt;

        if (Raylib.IsKeyPressed(KeyboardKey.M))
            _audio.ToggleMute();

        if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
        {
            _selectedDifficulty = (_selectedDifficulty - 1 + _difficulties.Length) % _difficulties.Length;
            _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
        {
            _selectedDifficulty = (_selectedDifficulty + 1) % _difficulties.Length;
            _audio.PlayTurn();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _audio.PlayEat(2);
            float tick = _difficulties[_selectedDifficulty].TickInterval;
            _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio, tick));
        }
    }

    public void Draw()
    {
        Raylib.ClearBackground(Palette.Background);

        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        // Griglia decorativa sottile sullo sfondo
        const int step = 48;
        for (int x = 0; x < w; x += step)
            Raylib.DrawLine(x, 0, x, h, Palette.GridLine);
        for (int y = 0; y < h; y += step)
            Raylib.DrawLine(0, y, w, y, Palette.GridLine);

        // Titolo con leggera fluttuazione verticale
        int titleY = (int)(h * 0.24f + MathF.Sin(_animTime * 2.5f) * 6f);
        PixelFont.DrawCentered("SNAKE", cx, titleY, 12, Palette.SnakeHead);
        PixelFont.DrawCentered("ARCADE EDITION", cx, titleY + 100, 3, Palette.TextMuted);

        // Selettore difficolta
        int diffY = (int)(h * 0.50f);
        PixelFont.DrawCentered("SPEED MODE", cx, diffY - 32, 2, Palette.TextMuted);

        string diffLabel = $"<  {_difficulties[_selectedDifficulty].Label}  >";
        PixelFont.DrawCentered(diffLabel, cx, diffY, 4, Palette.Food);

        // Call to action lampeggiante
        bool blink = ((int)(_animTime * 2.4f) % 2) == 0;
        if (blink)
        {
            PixelFont.DrawCentered("PRESS ENTER TO START", cx, (int)(h * 0.66f), 3, Palette.TextPrimary);
        }

        // Controlli
        PixelFont.DrawCentered("WASD / ARROWS TO MOVE   -   M TO MUTE   -   F1 CRT", cx, h - 56, 2, Palette.TextMuted);
    }
}