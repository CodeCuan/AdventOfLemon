using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 17, "Containers")]
public class Day17Containers : Puzzle
{
    public override object? PartOne() => GetCombinationCount(AdventData2015.Day17Containers, 150);

    public override object? PartTwo() => CountCombinationsMin(AdventData2015.Day17Containers, 150);

    public int GetCombinationCount(string input, int targetVolume)
    {
        var containerSizes = DataParser.SplitDataLineToLong(input).OrderDescending().ToList();
        return CountCombinations(containerSizes, targetVolume);
    }

    public int CountCombinationsMin(string input, int targetVolume)
    {
        var containerSizes = DataParser.SplitDataLineToLong(input).OrderDescending().ToList();
        return CountCombinationsMin(containerSizes, targetVolume);
    }

    private int CountCombinations(List<long> containers, int targetVolume, int currentIndex = 0)
    {
        var combinations = GetAllCombinations(containers, targetVolume, []).ToList();
        foreach (var combi in combinations)
        {
            if (Log.IsDebugEnabled)
                Log.Debug(string.Join(", ", combi));
        }
        return combinations.Count;
    }

    private int CountCombinationsMin(List<long> containers, int targetVolume, int currentIndex = 0)
    {
        var combinations = GetAllCombinations(containers, targetVolume, [])
            .GroupBy(cl => cl.Count(i => i > 0));
        return combinations.MinBy(g => g.Key)!.Count();
    }

    private IEnumerable<List<long>> GetAllCombinations(
        List<long> containers,
        int targetVolume,
        List<long> activeList,
        int currentIndex = 0
    )
    {
        var activeSize = containers[currentIndex];
        var maxCount = targetVolume / activeSize;
        maxCount = Math.Min(maxCount, 1);
        currentIndex++;
        if (currentIndex == containers.Count)
        {
            if (targetVolume - maxCount * activeSize == 0)
            {
                activeList.Add(maxCount);
                yield return activeList;
            }
            yield break;
        }
        for (int i = 0; i <= maxCount; i++)
        {
            var remainingVolume = targetVolume - (int)(i * activeSize);
            if (remainingVolume == 0)
            {
                yield return [.. activeList, i];
            }
            else
            {
                var combinations = GetAllCombinations(
                    containers,
                    remainingVolume,
                    [.. activeList, i],
                    currentIndex
                );
                foreach (var combo in combinations)
                {
                    yield return combo;
                }
            }
        }
    }
}
