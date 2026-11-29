using System;
using Raylib_cs;

namespace Snake.Core;

public sealed class Game
{
    private readonly float _initialTickInterval;
    private readonly float _minTickInterval;
    private readonly float _speedStep;

    private float _tickInterval;
    private float _moveTimer;

    public Grid Grid { get; }
    public SnakeBody Snake { get; } = new();
    public Food Food { get; } = new();
    public InputBuffer InputBuffer { get; } = new();

    public GameState State { get; private set; } = GameState.Playing;
    public int Score { get; private set; }
    public int BestScore { get; private set; }

    /// <summary>
    /// Valore normalizzato [0..1] utile per interpolare visivamente il serpente tra due tick.
    /// </summary>
    public float MoveAlpha => State == GameState.Playing
        ? Math.Clamp(_moveTimer / _tickInterval, 0f, 1f)
        : 1f;

    public event Action? OnFoodEaten;
    public event Action? OnGameOver;
    public event Action<Direction>? OnDirectionChanged;

    public Game(
        int width = 20,
        int height = 20,
        float initialTickInterval = 0.13f,
        float minTickInterval = 0.055f,
        float speedStep = 0.003f)
    {
        Grid = new Grid(width, height);
        _initialTickInterval = initialTickInterval;
        _minTickInterval = minTickInterval;
        _speedStep = speedStep;
        _tickInterval = initialTickInterval;
    }

    public void Reset()
    {
        Score = 0;
        _tickInterval = _initialTickInterval;
        _moveTimer = 0f;
        InputBuffer.Clear();

        var center = new GridPoint(Grid.Width / 2, Grid.Height / 2);
        Snake.Reset(center, Direction.Right, initialLength: 3);
        Food.Respawn(Grid, Snake);

        State = GameState.Playing;
    }

    public void TogglePause()
    {
        if (State == GameState.Playing)
            State = GameState.Paused;
        else if (State == GameState.Paused)
            State = GameState.Playing;
    }

    public void Update(float dt)
    {
        if (State != GameState.Playing)
            return;

        PollInput();

        _moveTimer += dt;
        while (_moveTimer >= _tickInterval && State == GameState.Playing)
        {
            _moveTimer -= _tickInterval;
            StepSimulation();
        }
    }

    private void PollInput()
    {
        Direction? pressed = ReadDirectionInput();
        if (pressed is not Direction dir)
            return;

        InputBuffer.Enqueue(dir, Snake.CurrentDirection);
    }

    private static Direction? ReadDirectionInput()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.W) || Raylib.IsKeyPressed(KeyboardKey.Up))
            return Direction.Up;
        if (Raylib.IsKeyPressed(KeyboardKey.S) || Raylib.IsKeyPressed(KeyboardKey.Down))
            return Direction.Down;
        if (Raylib.IsKeyPressed(KeyboardKey.A) || Raylib.IsKeyPressed(KeyboardKey.Left))
            return Direction.Left;
        if (Raylib.IsKeyPressed(KeyboardKey.D) || Raylib.IsKeyPressed(KeyboardKey.Right))
            return Direction.Right;

        return null;
    }

    private void StepSimulation()
    {
        if (InputBuffer.TryDequeue(out Direction nextDir))
        {
            Snake.SetDirection(nextDir);
            OnDirectionChanged?.Invoke(nextDir);
        }

        Snake.Step();

        // Collisione con muri
        if (!Grid.IsInside(Snake.Head))
        {
            TriggerGameOver();
            return;
        }

        // Collisione con sé stesso
        if (Snake.HasSelfCollision())
        {
            TriggerGameOver();
            return;
        }

        // Raccolta cibo
        if (Snake.Head == Food.Position)
        {
            Score += 10;
            if (Score > BestScore)
                BestScore = Score;

            Snake.Grow(1);
            _tickInterval = Math.Max(_minTickInterval, _tickInterval - _speedStep);
            OnFoodEaten?.Invoke();

            if (!Food.Respawn(Grid, Snake))
            {
                State = GameState.Victory;
            }
        }
    }

    private void TriggerGameOver()
    {
        _moveTimer = 0f;
        State = GameState.GameOver;
        OnGameOver?.Invoke();
    }
}