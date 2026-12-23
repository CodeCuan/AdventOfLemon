namespace AdventOfLemon.Utilities.DataStructures;

public class Coordinate3D
{
    public override string ToString()
    {
        return $"{X},{Y},{Z}";
    }

    public long X { get; set; }
    public long Y { get; set; }
    public long Z { get; set; }

    public Coordinate3D(long x, long y, long z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>Parses exactly three whole numbers, such as "3,-4,5".</summary>
    public static Coordinate3D Parse(string input, char separator = ',')
    {
        var parts = input.Split(separator);
        if (
            parts.Length == 3
            && long.TryParse(parts[0], out var x)
            && long.TryParse(parts[1], out var y)
            && long.TryParse(parts[2], out var z)
        )
            return new(x, y, z);
        throw new FormatException($"'{input}' should be three numbers split by '{separator}'.");
    }

    public bool ContainsPoint(Coordinate3D point)
    {
        return point.X <= X && point.Y <= Y && point.Z <= Z;
    }

    /// <summary>The distance along each axis, ignoring direction.</summary>
    public Coordinate3D GetAbsoluteOffset(Coordinate3D toPoint)
    {
        return new Coordinate3D(
            Math.Abs(toPoint.X - X),
            Math.Abs(toPoint.Y - Y),
            Math.Abs(toPoint.Z - Z)
        );
    }

    public long GetDistanceSquared(Coordinate3D toPoint)
    {
        var x = X - toPoint.X;
        var y = Y - toPoint.Y;
        var z = Z - toPoint.Z;
        return x * x + y * y + z * z;
    }

    public long GetVolume()
    {
        return X * Y * Z;
    }
}
