using System;
using System.Numerics;
using Raylib_cs;

namespace Snake.Rendering;

public sealed class ScreenShake
{
    private float _trauma;
    private float _decayPerSecond = 2.8f;
    private float _maxOffsetPx = 10f;
    private float _time;
    
    public Vector2 CurrentOffset { get; private set; }

    public void AddTrauma(float amount)
    {
        _trauma = Math.Clamp(_trauma + amount, 0f, 1f);
    }

    public void Reset()
    {
        _trauma = 0f;
        _time = 0f;
        CurrentOffset = Vector2.Zero;
    }

    public void Update(float dt)
    {
        _time += dt * 45f;

        if (_trauma <= 0f)
        {
            _trauma = 0f;
            CurrentOffset = Vector2.Zero;
            return;
        }
        
        // Quadrato del trauma per una curva di intensità più naturale
        float shake = _trauma * _trauma;
        float nx = MathF.Sin(_time * 1.13f + 0.4f);
        float ny = MathF.Cos(_time * 1.37f + 1.9f);

        CurrentOffset = new Vector2(
            nx * _maxOffsetPx * shake,
            ny * _maxOffsetPx * shake
        );

        _trauma = Math.Max(0f, _trauma - _decayPerSecond * dt);
    }
}