using AdventOfLemon.Data;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2026;

[Puzzle(2026, 2, "Robot")]
public class Day2Robot : Puzzle
{
    private static string RobotInstructions => AdventData2026.Day2SampleData;
    private static Dictionary<char, int> charMap = new()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
    };

    public override object? PartOne() => GetRobotDistance(RobotInstructions);

    public override object? PartTwo() => GetPartTwo();

    public static int GetRobotDistance(string instructions)
    {
        int distance = 0;
        int waypointValue = 0;
        foreach (var nextWaypoint in instructions)
        {
            var nextWaypointValue = charMap[nextWaypoint];
            distance += nextWaypointValue - waypointValue;
            if (nextWaypointValue <= waypointValue)
                distance += 6;
            waypointValue = nextWaypointValue;
        }
        return distance;
    }

    public object? GetPartTwo()
    {
        return 0;
    }
}
