using System;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class MainMenuScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders? _shaders;
    private readonly Action? _requestExit;

    private readonly string[] _options = ["PLAY", "SETTINGS", "HOW TO PLAY", "EXIT"];
    private int _selectedIndex;

    public MainMenuScreen(
        ScreenManager screenManager,
        AudioManager audio,
        Shaders? shaders = null,
        Action? requestExit = null)
    {
        _screenManager = screenManager;
        _audio = audio;
        _shaders = shaders;
        _requestExit = requestExit;
    }

    public void Enter()
    {
        _selectedIndex = 0;
    }

    public void Exit()
    {
    }

    public void Update(float dt)
    {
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
                    _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio, _shaders!, _requestExit!));
                    break;
                case 1:
                    _screenManager.ChangeScreen(new SettingsScreen(_screenManager, _audio));
                    break;
                case 2:
                    _screenManager.ChangeScreen(new HowToPlayScreen(_screenManager, _audio, _shaders!, _requestExit!));
                    break;
                case 3:
                    if (_requestExit != null)
                        _requestExit.Invoke();
                    else
                        Raylib.CloseWindow();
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

        PixelFont.DrawCentered("SNAKE", cx, (int)(h * 0.22f), 11, Palette.SnakeHead);

        int startY = (int)(h * 0.44f);
        for (int i = 0; i < _options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            string label = selected ? $"> {_options[i]} <" : _options[i];
            Color color = selected ? Palette.SnakeHead : Palette.TextPrimary;
            PixelFont.DrawCentered(label, cx, startY + i * 48, 4, color);
        }
    }
}