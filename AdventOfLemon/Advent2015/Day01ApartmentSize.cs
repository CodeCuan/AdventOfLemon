using AdventOfLemon.Data;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 1, "Apartment Size")]
public class Day01ApartmentSize : Puzzle
{
    public override object? PartOne() => CalculateApartmentSize(AdventData2015.Day1Apartment);

    public override object? PartTwo() => CalculateBasementEntry(AdventData2015.Day1Apartment);

    public int CalculateApartmentSize(string input)
    {
        var floor = input.Count(c => c == '(') - input.Count(c => c == ')');
        return floor;
    }

    public int CalculateBasementEntry(string input)
    {
        int count = 0;
        var position = 0;
        foreach (var direction in input)
        {
            position += direction == '(' ? 1 : -1;
            count++;
            if (position < 0)
                return count;
        }
        throw new Exception("Basement not reached");
    }
}
