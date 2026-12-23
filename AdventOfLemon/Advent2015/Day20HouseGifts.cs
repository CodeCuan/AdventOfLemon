using AdventOfLemon.Framework;
using Google.OrTools.ConstraintSolver;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 20, "House Gifts")]
public class Day20HouseGifts : Puzzle
{
    private const int TargetPresents = 34000000;

    public override object? PartOne() => GetMinHouseNumber(TargetPresents);

    public override object? PartTwo() =>
        GetMinHouseNumber(TargetPresents, presentsPerHouse: 11, maxGifts: 50);

    public int GetMinHouseNumber(
        int targetPresents,
        int presentsPerHouse = 10,
        int? maxGifts = null
    )
    {
        int houseNumber = 1;
        while (true)
        {
            var presents = CountGifteres(houseNumber, maxGifts) * presentsPerHouse;
            if (presents >= targetPresents)
                return houseNumber;
            houseNumber++;
            if (houseNumber % 100_000 == 0)
                Log.Debug($"Checked up to house {houseNumber}, {presents} presents");
        }
    }

    public int CountGifteres(int houseNumber, int? maxGifts = null)
    {
        var factors = GetFactors(houseNumber, maxGifts);
        int totalPresents = factors.Sum(f => f);
        return totalPresents;
    }

    public List<int> GetFactors(int number, int? maxGifts)
    {
        var factors = new List<int>();
        var minNumber = 1;
        if (maxGifts.HasValue)
            minNumber = Math.Max(1, number / maxGifts.Value);
        for (int i = 1; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                factors.Add(i);
                var complement = number / i;
                if (complement != i)
                    factors.Add(complement);
            }
        }
        return factors.Where(f => f >= minNumber).ToList();
        ;
    }
}
