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
        HashSet<Coordinate2D.CoordinateKey> coordinates = [new Coordinate2D.CoordinateKey(x, y)];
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
            coordinates.Add(new Coordinate2D.CoordinateKey(x, y));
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
        HashSet<Coordinate2D.CoordinateKey> coordinates = [new Coordinate2D.CoordinateKey(0, 0)];
        bool isSanta = true;
        foreach (var direction in input)
        {
            switch (direction)
            {
                case '>':
                    deliverers[isSanta].X++;
                    break;
                case '<':
                    deliverers[isSanta].X--;
                    break;
                case '^':
                    deliverers[isSanta].Y++;
                    break;
                case 'v':
                    deliverers[isSanta].Y--;
                    break;
                default:
                    throw new Exception("Invalid direction");
            }
            coordinates.Add(deliverers[isSanta].Key);
            isSanta = !isSanta;
        }
        return coordinates.Count;
    }
}
