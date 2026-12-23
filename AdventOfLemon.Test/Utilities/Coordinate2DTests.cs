using AdventOfLemon.Constants;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Test.Utilities;

public class Coordinate2DTests
{
    [Fact]
    public void Equality_ComparesValues()
    {
        HashSet<Coordinate2D> points = [new(1, 2), new(1, 2), new(2, 1)];

        Assert.Equal(2, points.Count);
        Assert.Contains(new Coordinate2D(1, 2), points);
        Assert.True(new Coordinate2D(1, 2) == new Coordinate2D(1, 2));
    }

    [Theory]
    [InlineData("3,-4", ',')]
    [InlineData("3, -4", ',')]
    [InlineData("3x-4", 'x')]
    public void Parse_ReadsTwoNumbers(string input, char separator)
    {
        Assert.Equal(new Coordinate2D(3, -4), Coordinate2D.Parse(input, separator));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("1,2,3")]
    [InlineData("1,,2")]
    [InlineData("1,2,")]
    [InlineData("a,2")]
    public void Parse_RejectsAnythingElse(string input)
    {
        Assert.Throws<FormatException>(() => Coordinate2D.Parse(input));
    }

    [Fact]
    public void ToString_RoundTripsThroughParse()
    {
        var point = new Coordinate2D(-5, 6);
        Assert.Equal(point, Coordinate2D.Parse(point.ToString()));
    }

    [Fact]
    public void Operators_AddAndSubtractEachAxis()
    {
        Assert.Equal(new Coordinate2D(4, -2), new Coordinate2D(1, 2) + new Coordinate2D(3, -4));
        Assert.Equal(new Coordinate2D(-2, 6), new Coordinate2D(1, 2) - new Coordinate2D(3, -4));
    }

    [Theory]
    [InlineData(CardinalDirection.Up, 1, 10, 21)]
    [InlineData(CardinalDirection.Down, 1, 10, 19)]
    [InlineData(CardinalDirection.Left, 1, 9, 20)]
    [InlineData(CardinalDirection.Right, 1, 11, 20)]
    [InlineData(CardinalDirection.Up, 3, 10, 23)]
    [InlineData(CardinalDirection.Left, 3, 7, 20)]
    public void Step_MovesWithYPointingUp(
        CardinalDirection direction,
        long distance,
        long expectedX,
        long expectedY
    )
    {
        var moved = new Coordinate2D(10, 20).Step(direction, distance);
        Assert.Equal(new Coordinate2D(expectedX, expectedY), moved);
    }

    [Fact]
    public void Measurements_IgnoreDirection()
    {
        var a = new Coordinate2D(1, 7);
        var b = new Coordinate2D(4, 2);

        foreach (var (from, to) in new[] { (a, b), (b, a) })
        {
            Assert.Equal(8, from.GetManhattanDistance(to));
            Assert.Equal(new Coordinate2D(3, 5), from.GetAbsoluteOffset(to));
            Assert.Equal(15, from.GetArea(to));
            Assert.Equal(24, from.GetInclusiveArea(to));
        }
    }
}
