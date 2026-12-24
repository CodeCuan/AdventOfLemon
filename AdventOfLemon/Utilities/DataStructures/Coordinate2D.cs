using AdventOfLemon.Constants;

namespace AdventOfLemon.Utilities.DataStructures;

/// <summary>A point, or an offset between two points. Y points up, X points right.</summary>
public readonly record struct Coordinate2D(long X, long Y) : IComparable<Coordinate2D>
{
    /// <summary>Parses exactly two whole numbers, such as "3,-4".</summary>
    public static Coordinate2D Parse(string input, char separator = ',')
    {
        var parts = input.Split(separator);
        if (
            parts.Length == 2
            && long.TryParse(parts[0], out var x)
            && long.TryParse(parts[1], out var y)
        )
            return new(x, y);
        throw new FormatException($"'{input}' should be two numbers split by '{separator}'.");
    }

    public static Coordinate2D operator +(Coordinate2D left, Coordinate2D right) =>
        new(left.X + right.X, left.Y + right.Y);

    public static Coordinate2D operator -(Coordinate2D left, Coordinate2D right) =>
        new(left.X - right.X, left.Y - right.Y);

    /// <summary>Moves in a direction. Up increases Y.</summary>
    public Coordinate2D Step(CardinalDirection direction, long distance = 1) =>
        direction switch
        {
            CardinalDirection.Up => this with { Y = Y + distance },
            CardinalDirection.Down => this with { Y = Y - distance },
            CardinalDirection.Left => this with { X = X - distance },
            CardinalDirection.Right => this with { X = X + distance },
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
        };

    public long GetManhattanDistance(Coordinate2D toPoint) =>
        Math.Abs(toPoint.X - X) + Math.Abs(toPoint.Y - Y);

    /// <summary>The distance along each axis, ignoring direction.</summary>
    public Coordinate2D GetAbsoluteOffset(Coordinate2D toPoint) =>
        new(Math.Abs(toPoint.X - X), Math.Abs(toPoint.Y - Y));

    /// <summary>The area between two points, so points on the same line have no area.</summary>
    public long GetArea(Coordinate2D toPoint) => Math.Abs((X - toPoint.X) * (Y - toPoint.Y));

    /// <summary>The number of tiles in the rectangle, counting both corner tiles.</summary>
    public long GetInclusiveArea(Coordinate2D toPoint)
    {
        var offset = GetAbsoluteOffset(toPoint);
        return (offset.X + 1) * (offset.Y + 1);
    }

    public override string ToString() => $"{X},{Y}";

    public int CompareTo(Coordinate2D other)
    {
        var byY = Y.CompareTo(other.Y);
        return byY != 0 ? byY : X.CompareTo(other.X);
    }
}
