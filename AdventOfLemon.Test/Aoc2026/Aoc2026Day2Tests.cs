using AdventOfLemon.Advent2026;
using AdventOfLemon.Test.Framework;
using Xunit.Abstractions;

namespace AdventOfLemon.Test.Aoc2026;

public class Aoc2026Day2Tests(ITestOutputHelper output)
{
    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    [InlineData("obbvb", 16)]
    public void GetRobotDistance_ReturnsTotalDistance(string program, int expectedDistance)
    {
        Assert.Equal(expectedDistance, Day2Robot.GetRobotDistance(program));
    }

    [Theory]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void CountAndGetRobotDistance_ReturnsRearrangedDistance(
        string program,
        int expectedDistance
    )
    {
        var sut = new Day2Robot { Log = new TestPuzzleLog(output) };
        Assert.Equal(expectedDistance, sut.CountAndGetRobotDistance(program));
    }
}
