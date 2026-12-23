using System.Text.RegularExpressions;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 8, "Escape Data")]
public class Day08EscapeData : Puzzle
{
    private const string dataFile = "Day08DataInput.txt";

    public override object? PartOne() => EvaluateLinesFromFile(dataFile, false);

    public override object? PartTwo() => EvaluateLinesFromFile(dataFile, true);

    public int EvaluateLinesFromFile(string file, bool invert)
    {
        var lines = DataReader.ReadLines(file, 2015);
        return invert ? lines.Sum(ReverseEvaluateLine) : lines.Sum(EvaluateLine);
    }

    private static Regex NeedEscapeCharacters = new(@"[\\""]", RegexOptions.Compiled);

    public int ReverseEvaluateLine(string line)
    {
        return 2 + NeedEscapeCharacters.Matches(line).Count;
    }

    private static Regex HexadecRegex = new(
        @"\\x[0-9a-f]{2}",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public int EvaluateLine(string line)
    {
        var trimmedLine = line;
        var codeChars = line.Length;
        trimmedLine = trimmedLine.Replace(@"\\", ".");
        trimmedLine = trimmedLine.Replace(@"\""", ".");
        trimmedLine = trimmedLine.Trim('"');
        trimmedLine = HexadecRegex.Replace(trimmedLine, ".");
        var lineLength = trimmedLine.Length;
        return codeChars - lineLength;
    }
}
