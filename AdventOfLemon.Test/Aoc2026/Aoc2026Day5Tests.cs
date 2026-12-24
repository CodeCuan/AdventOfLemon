using AdventOfLemon.Advent2026;
using AdventOfLemon.Test.Framework;
using Xunit.Abstractions;

namespace AdventOfLemon.Test.Aoc2026;

public class Aoc2026Day5Tests(ITestOutputHelper output)
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    public void SolvePartOne_ReturnsExpected(string input, int expected)
    {
        var sut = new Day5Microwave { Log = new TestPuzzleLog(output) };
        Assert.Equal(expected, sut.ThreeNumberCombinations(input));
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public void SolvePartTwo_ReturnsExpected(string input, int expected)
    {
        var sut = new Day5Microwave { Log = new TestPuzzleLog(output) };
        Assert.Equal(expected, sut.UnlimitedCombinations(input));
    }
}
