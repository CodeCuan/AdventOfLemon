using AdventOfLemon.Advent2026;

namespace AdventOfLemon.Test.Aoc2026;

public class Aoc2026Day2Tests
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
}
