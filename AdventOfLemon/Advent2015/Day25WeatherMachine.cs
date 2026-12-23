using AdventOfLemon.Data;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 25, "Weather Machine")]
public class Day25WeatherMachine : Puzzle
{
    public override object? PartOne()
    {
        var codeNum = GetOrderAtPosition(AdventData2015.Day25Row, AdventData2015.Day25Column);
        Log.Debug($"Code number is {codeNum}");
        return GetPassword(codeNum);
    }

    private object GetPassword(
        long passIterations,
        long seedNumber = 20151125,
        long multiplyBy = 252533,
        long divideBy = 33554393
    )
    {
        for (long i = 1; i < passIterations; i++)
        {
            seedNumber = (seedNumber * multiplyBy) % divideBy;
        }
        return seedNumber;
    }

    public long GetOrderAtPosition(int row, int column)
    {
        int order = 0;
        for (int c = 1; c <= column; c++)
        {
            order += c;
        }
        for (int r = 2; r <= row; r++)
        {
            order += (column + r - 2);
        }
        return order;
    }
}
