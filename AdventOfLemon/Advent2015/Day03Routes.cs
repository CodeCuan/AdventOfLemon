using AdventOfLemon.Constants;
using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 3, "Routes")]
public class Day03Routes : Puzzle
{
    public override object? PartOne() => CountHouses(AdventData2015.Day3Routes);

    public override object? PartTwo() => CountHousesWithRobo(AdventData2015.Day3Routes);

    public int CountHouses(string input)
    {
        long x = 0;
        long y = 0;
        HashSet<Coordinate2D> coordinates = [new Coordinate2D(x, y)];
        foreach (var direction in input)
        {
            switch (direction)
            {
                case '>':
                    x++;
                    break;
                case '<':
                    x--;
                    break;
                case '^':
                    y++;
                    break;
                case 'v':
                    y--;
                    break;
                default:
                    throw new Exception("Invalid direction");
            }
            coordinates.Add(new Coordinate2D(x, y));
        }
        return coordinates.Count;
    }

    public int CountHousesWithRobo(string input)
    {
        Dictionary<bool, Coordinate2D> deliverers = new()
        {
            [true] = new Coordinate2D(0, 0), // Santa
            [false] = new Coordinate2D(0, 0), // Robo-Santa
        };
        HashSet<Coordinate2D> coordinates = [new Coordinate2D(0, 0)];
        bool isSanta = true;
        foreach (var direction in input)
        {
            switch (direction)
            {
                case '>':
                    deliverers[isSanta] = deliverers[isSanta].Step(CardinalDirection.Right);
                    break;
                case '<':
                    deliverers[isSanta] = deliverers[isSanta].Step(CardinalDirection.Left);
                    break;
                case '^':
                    deliverers[isSanta] = deliverers[isSanta].Step(CardinalDirection.Up);
                    break;
                case 'v':
                    deliverers[isSanta] = deliverers[isSanta].Step(CardinalDirection.Down);
                    break;
                default:
                    throw new Exception("Invalid direction");
            }
            coordinates.Add(deliverers[isSanta]);
            isSanta = !isSanta;
        }
        return coordinates.Count;
    }
}
