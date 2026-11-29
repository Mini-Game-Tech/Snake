using System;
using System.Numerics;
using Raylib_cs;
using Snake.Audio;
using Snake.Core;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class PlayScreen : IScreen
{
    private static int _sessionBestScore;

    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;
    private readonly Shaders _shaders;
    private readonly Action _requestExit;
    private readonly float _initialTickInterval;

    private readonly Game _game;
    private readonly Render _render = new();
    private readonly ParticleSystem _particles = new();
    private readonly ScreenShake _shake = new();

    private ArenaLayout _lastLayout;
    private int _eatStreak;
    private bool _initialized;
    private float _endTransitionTimer;
    private bool _pendingEndScreen;

    public PlayScreen(
        ScreenManager screenManager,
        AudioManager audio,
        Shaders shaders,
        Action requestExit,
        float initialTickInterval = 0.125f)
    {
        _screenManager = screenManager;
        _audio = audio;
        _shaders = shaders;
        _requestExit = requestExit;
        _initialTickInterval = initialTickInterval;
        _game = new Game(width: 20, height: 20, initialTickInterval: initialTickInterval);
    }

    public void Enter()
    {
        _game.OnDirectionChanged += HandleDirectionChanged;
        _game.OnFoodEaten += HandleFoodEaten;
        _game.OnGameOver += HandleGameOver;

        if (!_initialized)
        {
            _initialized = true;
            RestartRun();
        }
    }

    public void Exit()
    {
        _game.OnDirectionChanged -= HandleDirectionChanged;
        _game.OnFoodEaten -= HandleFoodEaten;
        _game.OnGameOver -= HandleGameOver;
    }

    public void Update(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.M))
        {
            _audio.ToggleMute();
        }

        if (_game.State == GameState.Playing &&
            (Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.P)))
        {
            _audio.PlayTurn();
            _screenManager.ChangeScreen(new PauseScreen(
                _screenManager,
                _audio,
                _shaders,
                _requestExit,
                this,
                _initialTickInterval
            ));
            return;
        }

        _game.Update(dt);
        _render.Update(dt);
        _particles.Update(dt);
        _shake.Update(dt);

        if (_game.Score > _sessionBestScore)
            _sessionBestScore = _game.Score;

        if (_game.State == GameState.Victory && !_pendingEndScreen)
        {
            _pendingEndScreen = true;
            _endTransitionTimer = 0.45f;
        }

        if (_pendingEndScreen)
        {
            _endTransitionTimer -= dt;
            if (_endTransitionTimer <= 0f)
            {
                _pendingEndScreen = false;
                int best = Math.Max(_game.BestScore, _sessionBestScore);
                _screenManager.ChangeScreen(new GameOverScreen(
                    _screenManager,
                    _audio,
                    _shaders,
                    _requestExit,
                    this,
                    _game.Score,
                    best,
                    _game.State == GameState.Victory,
                    _initialTickInterval
                ));
            }
        }
    }

    public void Draw()
    {
        _render.DrawFrame(_game, _particles, _shake, _audio.IsMuted, out _lastLayout);
    }

    private void RestartRun()
    {
        _eatStreak = 0;
        _pendingEndScreen = false;
        _endTransitionTimer = 0f;
        _particles.Clear();
        _shake.Reset();
        _game.Reset();
    }

    private void HandleDirectionChanged(Direction _)
    {
        _audio.PlayTurn();
    }

    private void HandleFoodEaten()
    {
        _audio.PlayEat(_eatStreak++);

        Vector2 pos = _lastLayout.CellCenter(_game.Food.Position);
        _particles.EmitBurst(pos, Palette.Food, count: 20, minSpeed: 60f, maxSpeed: 230f);
        _shake.AddTrauma(0.22f);
    }

    private void HandleGameOver()
    {
        _eatStreak = 0;
        _audio.PlayGameOver();

        Vector2 headPos = _lastLayout.InterpolatedCellCenter(
            _game.Snake.Segments[0].Previous,
            _game.Snake.Segments[0].Current,
            _game.MoveAlpha
        );
        _particles.EmitBurst(headPos, Palette.SnakeDead, count: 36, minSpeed: 90f, maxSpeed: 320f);
        _shake.AddTrauma(0.65f);

        _pendingEndScreen = true;
        _endTransitionTimer = 0.55f;
    }
}