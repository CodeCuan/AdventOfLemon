using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 14, "Reindeer Speed")]
public class Day14ReindeerSpeed : Puzzle
{
    public override object? PartOne() => GetMaxTravel(2503, AdventData2015.Day14Speeds);

    public override object? PartTwo() => GetMaxPoints(2503, AdventData2015.Day14Speeds);

    private int GetMaxPoints(int totalTTime, string input)
    {
        DefaultDictionary<string, int> points = [];
        var inputLines = DataParser.SplitLines(input);
        for (int currentTime = 1; currentTime <= totalTTime; currentTime++)
        {
            var winningReindeers = inputLines.GroupBy(line =>
                GetDistanceTravelled(currentTime, line)
            );
            foreach (var reinDeer in winningReindeers.MaxBy(g => g.Key)!)
            {
                points[reinDeer]++;
            }
        }
        return points.Values.Max();
    }

    public int GetMaxTravel(int totalTTime, string input)
    {
        var maxDistance = DataParser
            .SplitLines(input)
            .Max(line => GetDistanceTravelled(totalTTime, line));

        return maxDistance;
    }

    public int GetDistanceTravelled(int totalTTime, string record)
    {
        var data = record.Split(' ');
        var speed = int.Parse(data[3]);
        var flyTime = int.Parse(data[6]);
        var restTime = int.Parse(data[13]);
        var travelTime = GetTravelTime(totalTTime, flyTime, restTime);
        return speed * travelTime;
    }

    public int GetTravelTime(int totalTTime, int flyTime, int restTime)
    {
        var fullCycles = totalTTime / (flyTime + restTime);
        var extraTime = Math.Min(flyTime, totalTTime % (flyTime + restTime));
        return fullCycles * flyTime + extraTime;
    }
}
