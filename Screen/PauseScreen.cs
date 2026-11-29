using System;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class PauseScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders _shaders;
    private readonly Action _requestExit;
    private readonly PlayScreen _pausedScreen;
    private readonly float _initialTickInterval;

    private readonly string[] _options = ["RESUME", "RESTART", "MAIN MENU"];
    private int _selectedIndex;

    public PauseScreen(
        ScreenManager screenManager,
        AudioManager audio,
        Shaders shaders,
        Action requestExit,
        PlayScreen pausedScreen,
        float initialTickInterval)
    {
        _screenManager = screenManager;
        _audio = audio;
        _shaders = shaders;
        _requestExit = requestExit;
        _pausedScreen = pausedScreen;
        _initialTickInterval = initialTickInterval;
    }

    public void Enter() => _selectedIndex = 0;
    public void Exit() { }

    public void Update(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.P))
        {
            _audio.PlayTurn();
            _screenManager.ChangeScreen(_pausedScreen);
            return;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.W))
        {
            _selectedIndex = (_selectedIndex - 1 + _options.Length) % _options.Length;
            _audio.PlayTurn();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down) || Raylib.IsKeyPressed(KeyboardKey.S))
        {
            _selectedIndex = (_selectedIndex + 1) % _options.Length;
            _audio.PlayTurn();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            _audio.PlayEat(1);
            ExecuteSelection();
        }
    }

    public void Draw()
    {
        _pausedScreen.Draw();

        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        Raylib.DrawRectangle(0, 0, w, h, new Color(10, 13, 19, 195));

        PixelFont.DrawCentered("PAUSED", cx, (int)(h * 0.28f), 8, Palette.TextPrimary);

        int startY = (int)(h * 0.46f);
        for (int i = 0; i < _options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            string label = selected ? $"> {_options[i]} <" : _options[i];
            Color color = selected ? Palette.SnakeHead : Palette.TextMuted;
            PixelFont.DrawCentered(label, cx, startY + i * 48, 4, color);
        }
    }

    private void ExecuteSelection()
    {
        switch (_selectedIndex)
        {
            case 0:
                _screenManager.ChangeScreen(_pausedScreen);
                break;
            case 1:
                _screenManager.ChangeScreen(new PlayScreen(
                    _screenManager,
                    _audio,
                    _shaders,
                    _requestExit,
                    _initialTickInterval
                ));
                break;
            case 2:
                _screenManager.ChangeScreen(new MenuScreen(
                    _screenManager,
                    _audio,
                    _shaders,
                    _requestExit
                ));
                break;
        }
    }
}