using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.Extensions;

namespace AdventOfLemon.Advent2026;

[Puzzle(2026, 1, "Crates")]
public class Day1Crates : Puzzle
{
    private List<int> inventoryList = DataParser.ParseDataIntoIntList(
        AdventData2026.Day1SampleData
    );

    private Dictionary<long, int> GetInventoryDict()
    {
        Dictionary<long, int> inventoryDict = new();
        foreach (var item in inventoryList)
        {
            inventoryDict.AddOrIncrement(item, 1);
        }
        return inventoryDict;
    }

    public override object? PartOne() => SolveSolutionOne();

    public long SolveSolutionOne()
    {
        var inventoryDict = GetInventoryDict();
        var highestThree = inventoryDict.OrderByDescending(x => x.Value).Take(3).ToList();

        Log.Info(
            $"The highest three items are: {string.Join(", ", highestThree.Select(x => x.Key))}"
        );
        var product = highestThree.Aggregate((long)1, (acc, x) => acc * x.Key);
        return product;
    }

    public override object? PartTwo()
    {
        var inventoryDict = GetInventoryDict();
        var lowestThree = inventoryDict.OrderBy(x => x.Value).Take(3).ToList();
        Log.Info(
            $"The lowest three items are: {string.Join(", ", lowestThree.Select(x => x.Key))}"
        );
        var productLowest = lowestThree.Aggregate((long)1, (acc, x) => acc * x.Key);
        return productLowest;
    }
}
