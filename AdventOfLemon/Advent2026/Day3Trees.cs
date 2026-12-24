using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Advent2026;

[Puzzle(2026, 3, "Trees")]
public class Day3Trees : Puzzle
{
    public override object? PartOne()
    {
        return CountTrees(AdventData2026.Day3SampleData);
    }

    public override object? PartTwo()
    {
        return CountTreesRotated(AdventData2026.Day3SampleData);
    }

    public int CountTreesRotated(string map)
    {
        var treeMap = new Grid2D(map, '#');
        var treeCounter = 0;
        var gridsFound = 0;
        foreach (var tree in treeMap.Points.Keys)
        {
            Log.Debug($"Tree at {tree}");
            treeCounter++;
            var treeHeight = tree.Y;
            foreach (var neighbour in treeMap.Points.Skip(treeCounter).Where(n => n.Key.X > tree.X))
            {
                Log.Debug($"Neighbour at {neighbour}");
                if (CanSkipScanning(treeMap, tree, neighbour.Key))
                    break;
                if (NotWorthTrying(treeMap, tree, neighbour.Key))
                    continue;
                if (PairsMakeRotatedGrid(treeMap, tree, neighbour.Key))
                    gridsFound++;
            }
        }
        return gridsFound;
    }

    private bool NotWorthTrying(Grid2D treeMap, Coordinate2D downLeft, Coordinate2D downRight)
    {
        // top right coord would be too high
        return treeMap.Size.Y <= downRight.Y + downRight.X - downLeft.X;
    }

    private bool CanSkipScanning(Grid2D treeMap, Coordinate2D downLeft, Coordinate2D upRight)
    {
        // top left coordinate is negative from this Y onwards
        return downLeft.X + downLeft.Y - upRight.Y < 0;
    }

    private bool PairsMakeRotatedGrid(Grid2D treeMap, Coordinate2D downLeft, Coordinate2D downRight)
    {
        var vector = downRight - downLeft;
        var upRight = downRight + new Coordinate2D(-vector.Y, vector.X);
        var upLeft = downLeft + new Coordinate2D(-vector.Y, vector.X);

        if (treeMap.Points.ContainsKey(upLeft) && treeMap.Points.ContainsKey(upRight))
        {
            Log.Debug($"Grid found at {downLeft}, {downRight}");
            return true;
        }
        return false;
    }

    public int CountTrees(string map)
    {
        var treeMap = new Grid2D(map, '#');
        var treeCounter = 0;
        var gridsFound = 0;
        foreach (var tree in treeMap.Points.Keys)
        {
            Log.Debug($"Tree at {tree}");
            treeCounter++;
            var treeHeight = tree.Y;
            foreach (var neighbour in treeMap.Points.Skip(treeCounter))
            {
                if (neighbour.Key.Y != treeHeight)
                    break;
                Log.Debug($"Neighbour at {neighbour}");
                if (PairsMakeGrid(treeMap, tree, neighbour.Key))
                    gridsFound++;
            }
        }
        return gridsFound;
    }

    private bool PairsMakeGrid(Grid2D treeMap, Coordinate2D downLeft, Coordinate2D downRight)
    {
        var distance = downRight.X - downLeft.X;
        var upLeft = new Coordinate2D(downLeft.X, downLeft.Y + distance);
        var upRight = new Coordinate2D(downRight.X, downRight.Y + distance);
        if (treeMap.Points.ContainsKey(upLeft) && treeMap.Points.ContainsKey(upRight))
        {
            Log.Debug($"Grid found at {downLeft}, {downRight}");
            return true;
        }
        return false;
    }
}
