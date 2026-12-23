using System.Data;
using AdventOfLemon.Utilities.DataStructures;
using AdventOfLemon.Utilities.Extensions;

namespace AdventOfLemon.Utilities;

public class DataParser
{
    public static Dictionary<char, int> ProcessStringFrequencies(string source)
    {
        return source.Aggregate(
            new Dictionary<char, int>(),
            (dict, c) =>
            {
                dict.AddOrIncrement(c, 1);
                return dict;
            }
        );
    }

    public static List<int> ParseDataIntoIntList(string input)
    {
        return
        [
            .. input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(int.Parse),
        ];
    }

    public static List<List<int>> ParseDataIntoIntLists(string input, bool noSeperator = false)
    {
        return
        [
            .. input
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(entry => ParseDataLine(entry, noSeperator)),
        ];
    }

    public static List<int> ParseDataLine(string input, bool noSeperator = false)
    {
        List<int> partsList = new List<int>();
        IEnumerable<string> parts = noSeperator
            ? input.ToArray().Select(x => x.ToString())
            : input.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            partsList.Add(int.Parse(part));
        }
        return partsList;
    }

    public static List<string> SplitLines(string input, bool toLower = false, bool trim = true)
    {
        return
        [
            .. input
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(row => FormatLine(row, toLower, trim)),
        ];
    }

    private static string FormatLine(string line, bool toLower, bool trim)
    {
        if (toLower)
            line = line.ToLower();
        return trim ? line.Trim() : line;
    }

    public static List<long> SplitDataLineToLong(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse)
            .ToList();
    }

    public static List<List<char>> ParseDataIntoString(string input)
    {
        var result = new List<List<char>>();
        foreach (var entry in input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            result.Add(entry.Trim().ToList());
        }
        return result;
    }

    public static List<Coordinate3D> ParseDataIntoCoordinate3D(string input)
    {
        return input
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(row => Coordinate3D.Parse(row))
            .ToList();
    }
}
