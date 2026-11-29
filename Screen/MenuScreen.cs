using System;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class MenuScreen : IScreen
{
    private enum MenuView
    {
        Main,
        Settings
    }

    private enum MainItem
    {
        Play,
        HowToPlay,
        Speed,
        Settings,
        Exit
    }

    private enum SettingsItem
    {
        Volume,
        Mute,
        CrtShader,
        Back
    }

    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders _shaders;
    private readonly Action _requestExit;

    private readonly (string Label, float TickInterval)[] _difficulties =
    [
        ("CHILL", 0.16f),
        ("ARCADE", 0.125f),
        ("TURBO", 0.085f)
    ];

    private MenuView _view = MenuView.Main;
    private int _selectedDifficulty = 1;
    private int _mainIndex;
    private int _settingsIndex;
    private float _animTime;

    public MenuScreen(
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
        _animTime = 0f;
        _view = MenuView.Main;
        _mainIndex = 0;
        _settingsIndex = 0;
    }

    public void Exit()
    {
    }

    public void Update(float dt)
    {
        _animTime += dt;

        if (Raylib.IsKeyPressed(KeyboardKey.M))
        {
            _audio.ToggleMute();
        }

        if (_view == MenuView.Main)
        {
            UpdateMainView();
        }
        else
        {
            UpdateSettingsView();
        }
    }

    private void UpdateMainView()
    {
        int count = Enum.GetValues<MainItem>().Length;

        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
        {
            _mainIndex = (_mainIndex - 1 + count) % count;
            _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
        {
            _mainIndex = (_mainIndex + 1) % count;
            _audio.PlayTurn();
        }

        MainItem current = (MainItem)_mainIndex;

        if (current == MainItem.Speed)
        {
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
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            switch (current)
            {
                case MainItem.Play:
                    _audio.PlayEat(2);
                    float tick = _difficulties[_selectedDifficulty].TickInterval;
                    _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio, _shaders, _requestExit, tick));
                    break;

                case MainItem.HowToPlay:
                    _audio.PlayTurn();
                    _screenManager.ChangeScreen(new HowToPlayScreen(_screenManager, _audio, _shaders, _requestExit));
                    break;

                case MainItem.Speed:
                    _selectedDifficulty = (_selectedDifficulty + 1) % _difficulties.Length;
                    _audio.PlayTurn();
                    break;

                case MainItem.Settings:
                    _audio.PlayTurn();
                    _settingsIndex = 0;
                    _view = MenuView.Settings;
                    break;

                case MainItem.Exit:
                    _requestExit();
                    break;
            }
        }
    }

    private void UpdateSettingsView()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
            _audio.PlayTurn();
            _view = MenuView.Main;
            return;
        }

        int count = Enum.GetValues<SettingsItem>().Length;

        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
        {
            _settingsIndex = (_settingsIndex - 1 + count) % count;
            _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
        {
            _settingsIndex = (_settingsIndex + 1) % count;
            _audio.PlayTurn();
        }

        SettingsItem current = (SettingsItem)_settingsIndex;

        if (current == SettingsItem.Volume)
        {
            const float step = 0.05f;
            if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
            {
                _audio.MasterVolume -= step;
                _audio.PlayTurn();
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
            {
                _audio.MasterVolume += step;
                _audio.PlayTurn();
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            switch (current)
            {
                case SettingsItem.Volume:
                    _audio.MasterVolume = _audio.MasterVolume >= 0.95f ? 0.25f : _audio.MasterVolume + 0.25f;
                    _audio.PlayTurn();
                    break;

                case SettingsItem.Mute:
                    _audio.ToggleMute();
                    _audio.PlayTurn();
                    break;

                case SettingsItem.CrtShader:
                    _shaders.Enabled = !_shaders.Enabled;
                    _audio.PlayTurn();
                    break;

                case SettingsItem.Back:
                    _audio.PlayTurn();
                    _view = MenuView.Main;
                    break;
            }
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

        int titleY = (int)(h * 0.16f + MathF.Sin(_animTime * 2.5f) * 5f);
        PixelFont.DrawCentered("SNAKE", cx, titleY, 11, Palette.SnakeHead);
        PixelFont.DrawCentered("ARCADE EDITION", cx, titleY + 90, 3, Palette.TextMuted);

        if (_view == MenuView.Main)
        {
            DrawMainMenu(cx, h);
        }
        else
        {
            DrawSettingsMenu(cx, h);
        }

        string footer = _view == MenuView.Main
            ? "UP/DOWN SELECT   -   LEFT/RIGHT SPEED   -   ENTER CONFIRM"
            : "UP/DOWN SELECT   -   LEFT/RIGHT ADJUST   -   ESC BACK";
        PixelFont.DrawCentered(footer, cx, h - 48, 2, Palette.TextMuted);
    }

    private void DrawMainMenu(int cx, int h)
    {
        int startY = (int)(h * 0.41f);
        int spacing = 46;

        string[] labels =
        [
            "PLAY",
            "HOW TO PLAY",
            $"SPEED: < {_difficulties[_selectedDifficulty].Label} >",
            "SETTINGS",
            "EXIT"
        ];

        for (int i = 0; i < labels.Length; i++)
        {
            bool selected = i == _mainIndex;
            string text = selected ? $"> {labels[i]} <" : labels[i];
            Color color = selected
                ? ((MainItem)i == MainItem.Exit ? Palette.SnakeDead : Palette.SnakeHead)
                : Palette.TextPrimary;

            PixelFont.DrawCentered(text, cx, startY + i * spacing, 4, color);
        }
    }

    private void DrawSettingsMenu(int cx, int h)
    {
        int startY = (int)(h * 0.41f);
        int spacing = 46;

        PixelFont.DrawCentered("SETTINGS", cx, startY - 46, 4, Palette.Food);

        int volPercent = (int)MathF.Round(_audio.MasterVolume * 100f);
        string[] labels =
        [
            $"VOLUME: < {volPercent}% >",
            $"MUTE: {(_audio.IsMuted ? "ON" : "OFF")}",
            $"CRT SHADER: {(_shaders.Enabled ? "ON" : "OFF")}",
            "BACK"
        ];

        for (int i = 0; i < labels.Length; i++)
        {
            bool selected = i == _settingsIndex;
            string text = selected ? $"> {labels[i]} <" : labels[i];
            Color color = selected ? Palette.SnakeHead : Palette.TextPrimary;

            PixelFont.DrawCentered(text, cx, startY + i * spacing, 3, color);
        }
    }
}