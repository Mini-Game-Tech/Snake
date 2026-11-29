using System.Numerics;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class MainMenuScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;

    private float _animTime;
    private int _selectedIndex = 0;
    private readonly string[] _options = ["PLAY", "SETTINGS", "HOW TO PLAY", "QUIT"];

    public MainMenuScreen(ScreenManager screenManager, AudioManager audio)
    {
        _screenManager = screenManager;
        _audio = audio;
    }

    public void Enter() => _animTime = 0f;

    public void Exit() { }

    public void Update(float dt)
    {
        _animTime += dt;

        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
        {
            _selectedIndex--;
            if (_selectedIndex < 0) _selectedIndex = _options.Length - 1;
            _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
        {
            _selectedIndex++;
            if (_selectedIndex >= _options.Length) _selectedIndex = 0;
            _audio.PlayTurn();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _audio.PlayEat(2);
            switch (_selectedIndex)
            {
                case 0:
                    _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio));
                    break;
                case 1:
                    _screenManager.ChangeScreen(new SettingsScreen(_screenManager, _audio));
                    break;
                case 2:
                    _screenManager.ChangeScreen(new HowToPlayScreen(_screenManager, _audio));
                    break;
                case 3:
                    Raylib.CloseWindow();
                    break;
            }
        }
    }

    public void Draw()
    {
        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        // Sfondo graduale
        for (int y = 0; y < h; y++)
        {
            float t = (float)y / h;
            Color c = Color.Lerp(new Color(14, 17, 24, 255), new Color(22, 27, 38, 255), t);
            Raylib.DrawLine(0, y, w, y, c);
        }

        // Griglia sottile
        const int step = 64;
        for (int x = 0; x < w; x += step)
            Raylib.DrawLine(x, 0, x, h, new Color(34, 41, 56, 200));
        for (int y = 0; y < h; y += step)
            Raylib.DrawLine(0, y, w, y, new Color(34, 41, 56, 200));

        // Titolo animato
        int titleY = (int)(h * 0.18f + MathF.Sin(_animTime * 3.0f) * 8f);
        PixelFont.DrawCentered("SNAKE", cx, titleY, 24, new Color(74, 222, 128, 255));
        PixelFont.DrawCentered("ARCADE EDITION", cx, titleY + 64, 6, new Color(148, 163, 184, 255));

        // Opzioni
        int startY = (int)(h * 0.55f);
        for (int i = 0; i < _options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            int optionY = startY + i * 56;

            Color labelColor = selected ? new Color(74, 222, 128) : new Color(148, 163, 184);
            Color bgColor = selected ? new Color(74, 222, 128, 40) : new Color(0, 0, 0, 0);

            // Sfondo opzione selezionata
            if (selected)
            {
                Raylib.DrawRectangle(cx - 120, optionY - 8, 240, 40, bgColor);
            }

            PixelFont.DrawCentered(_options[i], cx, optionY, 5, labelColor);
        }

        // Istruzioni rapide
        PixelFont.DrawCentered("WASD / ARROWS TO MOVE  -  M TO MUTE  -  F1 CRT", cx, h - 40, 3, new Color(100, 120, 140, 200));
    }
}