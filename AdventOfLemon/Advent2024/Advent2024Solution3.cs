using System.Text.RegularExpressions;
using AdventOfLemon.Data;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2024;

[Puzzle(2024, 3, "Corrupt Data")]
public class Advent2024Solution3 : Puzzle
{
    public int Solve(string input)
    {
        return Regex
            .Matches(input, @"mul\((\-?\d+),(\-?\d+)\)")
            .Select(m => (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)))
            .Select(t => t.Item1 * t.Item2)
            .Sum();
    }

    public int Solve2(string input)
    {
        var filtered = Regex.Replace(input, @"don't\(\).*?do\(\)", "");
        filtered = Regex.Replace(filtered, @"don't\(\).*?$", "");
        return Regex
            .Matches(filtered, @"mul\((\-?\d+),(\-?\d+)\)")
            .Select(m => (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)))
            .Select(t => t.Item1 * t.Item2)
            .Sum();
    }

    public override object? PartOne() => Solve(AdventData2024.PuzzleThreeCorruptData);

    public override object? PartTwo() => Solve2(AdventData2024.PuzzleThreeCorruptData);
}
