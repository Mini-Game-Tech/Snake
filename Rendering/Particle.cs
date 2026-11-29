using System.Numerics;
using Raylib_cs;

namespace Snake.Rendering;

public struct Particle
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float Radius;
    public float InitialRadius;
    public float Life;
    public float MaxLife;
    public float Drag;
    public Color Color;

    public readonly bool IsAlive => Life > 0f;
}