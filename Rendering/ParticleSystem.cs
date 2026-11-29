using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace Snake.Rendering;

public sealed class ParticleSystem
{
    private readonly List<Particle> _particles = new(256);
    private readonly Random _rng = new();

    public void Clear() => _particles.Clear();

    public void EmitBurst(Vector2 origin, Color baseColor, int count = 18, float minSpeed = 50f, float maxSpeed = 220f)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (float)(_rng.NextDouble() * Math.PI * 2.0);
            float speed = minSpeed + (float)_rng.NextDouble() * (maxSpeed - minSpeed);
            float life = 0.25f + (float)_rng.NextDouble() * 0.35f;
            float radius = 2.5f + (float)_rng.NextDouble() * 4.5f;

            _particles.Add(new Particle
            {
                Position = origin,
                Velocity = new Vector2(MathF.Cos(angle) * speed, MathF.Sin(angle) * speed),
                Radius = radius,
                InitialRadius = radius,
                Life = life,
                MaxLife = life,
                Drag = 6.5f,
                Color = baseColor
            });
        }
    }

    public void Update(float dt)
    {
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Life -= dt;

            if (p.Life <= 0f)
            {
                _particles.RemoveAt(i);
                continue;
            }

            float damping = MathF.Max(0f, 1f - p.Drag * dt);
            p.Velocity *= damping;
            p.Position += p.Velocity * dt;

            float t = Math.Clamp(p.Life / p.MaxLife, 0f, 1f);
            p.Radius = p.InitialRadius * t;
            p.Color.A = (byte)(255f * t);

            _particles[i] = p;
        }
    }

    public void Draw()
    {
        for (int i = 0; i < _particles.Count; i++)
        {
            var p = _particles[i];
            if (!p.IsAlive || p.Radius <= 0.2f) continue;
            Raylib.DrawCircleV(p.Position, p.Radius, p.Color);
        }
    }
}