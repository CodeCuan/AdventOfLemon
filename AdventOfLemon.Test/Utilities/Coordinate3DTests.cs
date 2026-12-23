using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Test.Utilities;

public class Coordinate3DTests
{
    [Fact]
    public void Parse_ReadsThreeNumbers()
    {
        Assert.Equal("1,-2,3", Coordinate3D.Parse("1x-2x3", 'x').ToString());
    }

    [Theory]
    [InlineData("1,2")]
    [InlineData("1,2,3,4")]
    [InlineData("1,,2,3")]
    [InlineData("1,2,c")]
    public void Parse_RejectsAnythingElse(string input)
    {
        Assert.Throws<FormatException>(() => Coordinate3D.Parse(input));
    }

    [Fact]
    public void GetDistanceSquared_IsExactForLargeValues()
    {
        // Above 2^53 a double can no longer hold every whole number.
        var distance = new Coordinate3D(0, 0, 0).GetDistanceSquared(new(100000001, 2, 0));
        Assert.Equal(10000000200000005, distance);
    }

    [Fact]
    public void ParseDataIntoCoordinate3D_ParsesEachRow()
    {
        var points = DataParser.ParseDataIntoCoordinate3D("1,2,3\n4,5,6");
        Assert.Equal(["1,2,3", "4,5,6"], points.Select(p => p.ToString()));
    }
}
