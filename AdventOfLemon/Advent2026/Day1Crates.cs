using AdventOfLemon.Data;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.Extensions;

namespace AdventOfLemon.Advent2026;

public class Day1Crates
{
    private List<int> inventoryList = DataParser.ParseDataIntoIntList(
        AdventData2026.Day1SampleData
    );

    public async Task Main()
    {
        SolveSolutionOne();
    }

    public void SolveSolutionOne()
    {
        Dictionary<long, int> inventoryDict = new();
        foreach (var item in inventoryList)
        {
            inventoryDict.AddOrIncrement(item, 1);
        }
        var highestThree = inventoryDict.OrderByDescending(x => x.Value).Take(3).ToList();

        Console.WriteLine(
            $"The highest three items are: {string.Join(", ", highestThree.Select(x => x.Key))}"
        );
        var product = highestThree.Aggregate((long)1, (acc, x) => acc * x.Key);
        Console.WriteLine($"The product of the highest three items is: {product}");

        var lowestThree = inventoryDict.OrderBy(x => x.Value).Take(3).ToList();
        Console.WriteLine(
            $"The lowest three items are: {string.Join(", ", lowestThree.Select(x => x.Key))}"
        );
        var productLowest = lowestThree.Aggregate((long)1, (acc, x) => acc * x.Key);
        Console.WriteLine($"The product of the lowest three items is: {productLowest}");
    }
}
