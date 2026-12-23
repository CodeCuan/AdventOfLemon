using AdventOfLemon.Advent2015;

namespace AdventOfLemon.Test.Aoc2015;

/// <summary>Samples that the solutions used to print before their real answers.</summary>
public class SampleAnswerTests
{
    [Theory]
    [InlineData(null, 62842880)]
    [InlineData(500, 57600000)]
    public void Day15_BestCookie(int? calories, long expected)
    {
        const string sample = """
            Butterscotch: capacity -1, durability -2, flavor 6, texture 3, calories 8
            Cinnamon: capacity 2, durability 3, flavor -2, texture -1, calories 3
            """;

        Assert.Equal(expected, new Day15Ingredients().GetTotalScore(sample, caloryReq: calories));
    }

    [Fact]
    public void Day17_ContainerCombinations()
    {
        const string sample = "20\n15\n10\n5\n5";

        Assert.Equal(4, new Day17Containers().GetCombinationCount(sample, 25));
        Assert.Equal(3, new Day17Containers().CountCombinationsMin(sample, 25));
    }

    [Fact]
    public void Day18_LightsWithStuckCorners()
    {
        const string sample = ".#.#.#\n...##.\n#....#\n..#...\n#.#..#\n####..";

        Assert.Equal(17, new Day18LightMap().CountLights(sample, 5, forceCorners: true));
    }

    [Fact]
    public void Day19_Molecules()
    {
        const string transformers = "e => H\ne => O\nH => HO\nH => OH\nO => HH";

        Assert.Equal(4, new Day19MoleculeFactory().CountDistinct("HOH", transformers));
        Assert.Equal(3, new Day19MoleculeFactory().CountMinTransformsBasic("HOH", transformers));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(7, 8)]
    [InlineData(8, 15)]
    [InlineData(9, 13)]
    [InlineData(10, 18)]
    public void Day20_PresentsPerHouse(int house, int expected)
    {
        Assert.Equal(expected, new Day20HouseGifts().CountGifteres(house));
    }

    [Fact]
    public void Day10_LookAndSay()
    {
        Assert.Equal("312211", new Day10IntFrequencyProcessor().ProcessRepeatedly("1", 5));
    }
}
