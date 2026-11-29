using System.Numerics;
using Raylib_cs;
using Snake.Core;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class PlayScreen : IScreen
{
    private readonly Game _game = new(width: 20, height: 20, initialTickInterval: 0.13f);
    private readonly Render _render = new();
    private readonly ParticleSystem _particles = new();
    private readonly ScreenShake _shake = new();

    private ArenaLayout _lastLayout;

    public void Enter()
    {
        _game.OnFoodEaten += HandleFoodEaten;
        _game.OnGameOver += HandleGameOver;
        RestartRun();
    }

    public void Exit()
    {
        _game.OnFoodEaten -= HandleFoodEaten;
        _game.OnGameOver -= HandleGameOver;
    }

    public void Update(float dt)
    {
        if (IsRestartRequested())
        {
            RestartRun();
            return;
        }

        _game.Update(dt);
        _render.Update(dt);
        _particles.Update(dt);
        _shake.Update(dt);
    }

    public void Draw()
    {
        _render.DrawFrame(_game, _particles, _shake, out _lastLayout);
    }

    private void RestartRun()
    {
        _particles.Clear();
        _shake.Reset();
        _game.Reset();
    }

    private void HandleFoodEaten()
    {
        Vector2 pos = _lastLayout.CellCenter(_game.Food.Position);
        _particles.EmitBurst(pos, Palette.Food, count: 20, minSpeed: 60f, maxSpeed: 230f);
        _shake.AddTrauma(0.22f);
    }

    private void HandleGameOver()
    {
        Vector2 headPos = _lastLayout.InterpolatedCellCenter(
            _game.Snake.Segments[0].Previous,
            _game.Snake.Segments[0].Current,
            _game.MoveAlpha
        );
        _particles.EmitBurst(headPos, Palette.SnakeDead, count: 36, minSpeed: 90f, maxSpeed: 320f);
        _shake.AddTrauma(0.65f);
    }

    private static bool IsRestartRequested() =>
        Raylib.IsKeyPressed(KeyboardKey.R) || Raylib.IsKeyPressed(KeyboardKey.Enter);
}