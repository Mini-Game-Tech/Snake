using System.Numerics;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class SettingsScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;

    private float _animTime;
    private int _selectedIndex = 0;
    private readonly string[] _options = ["DIFFICULTY", "KEY BINDINGS", "VOLUME", "BACK"];

    // Difficulty settings: (label, tick interval, color)
    private readonly (string Label, float TickInterval, Color Color)[] _difficulties =
    [
        ("CHILL", 0.16f, new Color(74, 222, 128)),
        ("ARCADE", 0.125f, new Color(251, 189, 50)),
        ("TURBO", 0.085f, new Color(248, 113, 113))
    ];

    private int _selectedDifficulty = 1;

    // Key bindings
    private readonly string[] _keyOptions = ["WASD", "ARROWS"];
    private int _selectedKeyBinding = 0;

    // Volume
    private float _volume = 0.75f;

    public SettingsScreen(ScreenManager screenManager, AudioManager audio)
    {
        _screenManager = screenManager;
        _audio = audio;
        _volume = audio.MasterVolume;
    }

    public void Enter() => _animTime = 0f;

    public void Exit() { }

    public void Update(float dt)
    {
        _animTime += dt;

        // Navigate up/down between main categories
        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
        {
            _selectedIndex--;
            if (_selectedIndex < 0) _selectedIndex = _options.Length - 1;
            if (_selectedIndex == 0 || _selectedIndex == 1 || _selectedIndex == 2) _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
        {
            _selectedIndex++;
            if (_selectedIndex >= _options.Length) _selectedIndex = 0;
            if (_selectedIndex == 0 || _selectedIndex == 1 || _selectedIndex == 2) _audio.PlayTurn();
        }

        // Select / adjust current category
        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _audio.PlayEat(2);
            switch (_selectedIndex)
            {
                case 0: // Difficulty - handled with left/right nav
                    break;
                case 1: // Key Bindings
                    _selectedKeyBinding = (_selectedKeyBinding + 1) % _keyOptions.Length;
                    ApplyKeyBinding(_selectedKeyBinding);
                    break;
                case 2: // Volume
                    // Volume adjusted with left/right keys below
                    break;
            }
        }

        // Navigate within sub-options
        if (_selectedIndex == 0) // Difficulty
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
            {
                _selectedDifficulty--;
                if (_selectedDifficulty < 0) _selectedDifficulty = _difficulties.Length - 1;
                _audio.PlayTurn();
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
            {
                _selectedDifficulty = (_selectedDifficulty + 1) % _difficulties.Length;
                _audio.PlayTurn();
            }
        }
        else if (_selectedIndex == 1) // Key Bindings
        {
            // Already cycled with Enter, no additional nav needed
        }
        else if (_selectedIndex == 2) // Volume
        {
            if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
            {
                _volume = MathF.Max(0.1f, _volume - 0.05f);
                _audio.MasterVolume = _volume;
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
            {
                _volume = MathF.Min(1.0f, _volume + 0.05f);
                _audio.MasterVolume = _volume;
            }
        }
    }

    private void ApplyKeyBinding(int index)
    {
        _audio.PlayTurn();
    }

    public void Draw()
    {
        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        // Sfondo
        Raylib.ClearBackground(new Color(14, 17, 24, 255));

        // Griglia
        const int step = 64;
        for (int x = 0; x < w; x += step)
            Raylib.DrawLine(x, 0, x, h, new Color(34, 41, 56, 200));
        for (int y = 0; y < h; y += step)
            Raylib.DrawLine(0, y, w, y, new Color(34, 41, 56, 200));

        // Titolo
        PixelFont.DrawCentered("SETTINGS", cx, (int)(h * 0.15f), 12, new Color(74, 222, 128));

        // Opzioni principali
        int startY = (int)(h * 0.35f);
        for (int i = 0; i < _options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            int optionY = startY + i * 50;

            Color labelColor = selected ? new Color(74, 222, 128) : new Color(148, 163, 184);

            if (selected)
            {
                Raylib.DrawRectangle(cx - 100, optionY - 4, 200, 36, new Color(74, 222, 128, 30));
            }

            PixelFont.DrawCentered(_options[i], cx, optionY, 5, labelColor);
        }

        // Dettagli della categoria selezionata
        int detailsY = startY + _selectedIndex * 50 + 40;

        switch (_selectedIndex)
        {
            case 0: // Difficulty
                DrawDifficultyDetails(cx, detailsY);
                break;
            case 1: // Key Bindings
                DrawKeyBindingDetails(cx, detailsY);
                break;
            case 2: // Volume
                DrawVolumeDetails(cx, detailsY);
                break;
        }

        // Indicator arrow
        PixelFont.DrawCentered("< >", cx + 180, detailsY - 10, 4, new Color(74, 222, 128));
    }

    private void DrawDifficultyDetails(int cx, int y)
    {
        var diff = _difficulties[_selectedDifficulty];
        PixelFont.DrawCentered("SELECT DIFFICULTY", cx, y, 4, diff.Color);
        PixelFont.DrawCentered(diff.Label, cx, y + 30, 8, diff.Color);
        PixelFont.DrawCentered($"Speed: {diff.TickInterval:F3}s per move", cx, y + 50, 4, new Color(148, 163, 184));
        PixelFont.DrawCentered("(Faster = harder)", cx, y + 70, 3, new Color(148, 163, 184));
    }

    private void DrawKeyBindingDetails(int cx, int y)
    {
        PixelFont.DrawCentered("SELECT KEY SCHEME", cx, y, 4, new Color(74, 222, 128));
        for (int i = 0; i < _keyOptions.Length; i++)
        {
            Color c = i == _selectedKeyBinding ? new Color(74, 222, 128) : new Color(148, 163, 184);
            PixelFont.DrawCentered(_keyOptions[i], cx, y + (i * 30 + 30), 6, c);
        }
        PixelFont.DrawCentered("PRESS ENTER TO CONFIRM", cx, y + _keyOptions.Length * 30 + 40, 3, new Color(148, 163, 184));
    }

    private void DrawVolumeDetails(int cx, int y)
    {
        PixelFont.DrawCentered("ADJUST VOLUME", cx, y, 4, new Color(74, 222, 128));
        // Visual volume bar
        float barWidth = 200f;
        float barHeight = 20f;
        float filledWidth = barWidth * _volume;

        Raylib.DrawRectangle(cx - 100, y + 30, (int)barWidth, (int)barHeight, new Color(34, 41, 56, 255));
        Raylib.DrawRectangle(cx - 100, y + 30, (int)filledWidth, (int)barHeight, new Color(74, 222, 128));
        Raylib.DrawRectangleLines(cx - 100, y + 30, (int)barWidth, (int)barHeight, new Color(148, 163, 184));

        string volumeText = $"Volume: {(int)(_volume * 100)}%";
        PixelFont.DrawCentered(volumeText, cx, y + 60, 5, new Color(241, 245, 249));
    }
}