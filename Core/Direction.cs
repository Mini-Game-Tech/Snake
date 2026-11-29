namespace Snake.Core;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public readonly record struct GridPoint(int X, int Y)
{
    public static GridPoint Zero => new(0, 0);

    public GridPoint Offset(Direction dir) => dir switch
    {
        Direction.Up => new GridPoint(X, Y - 1),
        Direction.Down => new GridPoint(X, Y + 1),
        Direction.Left => new GridPoint(X - 1, Y),
        Direction.Right => new GridPoint(X + 1, Y),
        _ => this
    };
}

public static class DirectionExtensions
{
    public static Direction Opposite(this Direction dir) => dir switch
    {
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        _ => dir
    };
}