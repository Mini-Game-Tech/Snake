using System;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class GameOverScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders _shaders;
    private readonly Action _requestExit;
    private readonly PlayScreen _frozenPlayScreen;
    private readonly int _score;
    private readonly int _bestScore;
    private readonly bool _isVictory;
    private readonly float _tickInterval;

    private readonly string[] _options = ["PLAY AGAIN", "MAIN MENU", "EXIT"];
    private int _selectedIndex;

    public GameOverScreen(
        ScreenManager screenManager,
        AudioManager audio,
        Shaders shaders,
        Action requestExit,
        PlayScreen frozenPlayScreen,
        int score,
        int bestScore,
        bool isVictory,
        float tickInterval)
    {
        _screenManager = screenManager;
        _audio = audio;
        _shaders = shaders;
        _requestExit = requestExit;
        _frozenPlayScreen = frozenPlayScreen;
        _score = score;
        _bestScore = bestScore;
        _isVictory = isVictory;
        _tickInterval = tickInterval;
    }

    public void Enter() => _selectedIndex = 0;
    public void Exit() { }

    public void Update(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            _audio.PlayEat(1);
            _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio, _shaders, _requestExit, _tickInterval));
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
            switch (_selectedIndex)
            {
                case 0:
                    _screenManager.ChangeScreen(new PlayScreen(_screenManager, _audio, _shaders, _requestExit, _tickInterval));
                    break;
                case 1:
                    _screenManager.ChangeScreen(new MenuScreen(_screenManager, _audio, _shaders, _requestExit));
                    break;
                case 2:
                    _requestExit();
                    break;
            }
        }
    }

    public void Draw()
    {
        _frozenPlayScreen.Draw();

        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        Raylib.DrawRectangle(0, 0, w, h, new Color(10, 13, 19, 205));

        string headline = _isVictory ? "VICTORY!" : "GAME OVER";
        Color headlineColor = _isVictory ? Palette.SnakeHead : Palette.SnakeDead;
        PixelFont.DrawCentered(headline, cx, (int)(h * 0.22f), 8, headlineColor);

        PixelFont.DrawCentered($"FINAL SCORE: {_score}", cx, (int)(h * 0.37f), 4, Palette.TextPrimary);
        PixelFont.DrawCentered($"BEST SCORE: {_bestScore}", cx, (int)(h * 0.44f), 3, Palette.TextMuted);

        if (_score > 0 && _score >= _bestScore)
        {
            PixelFont.DrawCentered("NEW RECORD!", cx, (int)(h * 0.50f), 3, Palette.Food);
        }

        int optionsY = (int)(h * 0.60f);
        for (int i = 0; i < _options.Length; i++)
        {
            bool selected = i == _selectedIndex;
            string label = selected ? $"> {_options[i]} <" : _options[i];
            Color color = selected
                ? (i == 2 ? Palette.SnakeDead : Palette.SnakeHead)
                : Palette.TextMuted;
            PixelFont.DrawCentered(label, cx, optionsY + i * 44, 4, color);
        }
    }
}