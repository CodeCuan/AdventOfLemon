using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2025;

[Puzzle(2025, 4, "Paper Mapper")]
public class Day04PaperMapper : Puzzle
{
    private const char roll = '@';
    List<List<char>> rolls = [];
    int width;
    int height;

    public override object? PartOne() => ParseRollsAvailable(AdventData2025.Day4Map, false);

    public override object? PartTwo() => ParseRollsAvailable(AdventData2025.Day4Map, true);

    private void LogRolls()
    {
        if (!Log.IsDebugEnabled)
            return;
        foreach (var row in rolls)
        {
            Log.Debug(string.Join("", row));
        }
    }

    public int ParseRollsAvailable(string input, bool recursive)
    {
        rolls = DataParser.ParseDataIntoString(input);
        LogRolls();
        return ParseRollsAvailable(rolls, recursive);
    }

    public int ParseRollsAvailable(List<List<char>> input, bool recursive, int passNumber = 0)
    {
        width = rolls[0].Count;
        height = rolls.Count;
        int removableRolls = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var currentChar = rolls[y][x];
                if (currentChar == 'x')
                    rolls[y][x] = '.';
                if (currentChar != roll)
                    continue;
                var neighbours = ParseNeighbours(x, y);
                if (neighbours < 4)
                {
                    removableRolls++;
                    if (recursive)
                        rolls[y][x] = 'x';
                }
            }
        }
        Log.Debug($"Removable Rolls pass {passNumber}: {removableRolls}");
        LogRolls();
        if (removableRolls > 0 && recursive)
        {
            removableRolls += ParseRollsAvailable(input, true, passNumber + 1);
        }

        return removableRolls;
    }

    public int ParseNeighbours(int x, int y)
    {
        int neighbours = 0;
        for (int ny = y - 1; ny <= y + 1; ny++)
        {
            for (int nx = x - 1; nx <= x + 1; nx++)
            {
                if (nx < 0 || ny < 0 || nx >= width || ny >= height)
                    continue;
                if (nx == x && ny == y)
                    continue;
                if (rolls[ny][nx] == roll)
                    neighbours++;
            }
        }
        return neighbours;
    }
}
