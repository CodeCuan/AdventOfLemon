using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 2, "Paper Sizing")]
public class Day02PaperSizing : Puzzle
{
    public override object? PartOne()
    {
        InitPoints(AdventData2015.Day2PaperSizes);
        return GetSurfaceArea();
    }

    public override object? PartTwo()
    {
        InitPoints(AdventData2015.Day2PaperSizes);
        return GetRibbonLength();
    }

    IList<Coordinate3D> points = [];

    public void InitPoints(string input)
    {
        points = DataParser
            .SplitLines(input)
            .Select(line => Coordinate3D.Parse(line, 'x'))
            .ToList();
    }

    public long GetSurfaceArea()
    {
        return points.Sum(GetWrappingForShape);
    }

    public long GetRibbonLength()
    {
        return points.Sum(GetRibbonForShape);
    }

    public long GetWrappingForShape(Coordinate3D shape)
    {
        IList<long> sideAreas = [shape.X * shape.Y, shape.Y * shape.Z, shape.Z * shape.X];
        var totalArea = 2 * sideAreas.Sum();
        var extraArea = sideAreas.Min();
        return totalArea + extraArea;
    }

    public long GetRibbonForShape(Coordinate3D shape)
    {
        IList<long> sideAreas = [shape.X + shape.Y, shape.Y + shape.Z, shape.Z + shape.X];
        return 2 * sideAreas.Min() + shape.GetVolume();
    }
}
