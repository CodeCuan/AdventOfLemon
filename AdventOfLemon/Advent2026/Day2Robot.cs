using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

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

    private static Dictionary<int, char> reverseCharMap = charMap.ToDictionary(
        x => x.Value,
        x => x.Key
    );

    public override object? PartOne() => GetRobotDistance(RobotInstructions);

    public override object? PartTwo() => CountAndGetRobotDistance(RobotInstructions);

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

    public int? CountAndGetRobotDistance(string instructions)
    {
        int distance = 0;
        var frequencies = DataParser.ProcessStringFrequencies(instructions);
        int lastWaypointValue = 0;
        Log.Info(
            $"Frequencies: {string.Join(", ", frequencies.Select(x => $"{x.Key}:{x.Value}"))}"
        );
        for (int rawWaypoint = charMap.Count; rawWaypoint > 0; rawWaypoint--)
        {
            var normalisedWaypoint = rawWaypoint % 6;
            if (!frequencies.TryGetValue(reverseCharMap[normalisedWaypoint], out int frequency))
                continue;
            distance += normalisedWaypoint - lastWaypointValue;
            distance += frequency * 6;
            Log.Debug(
                $"Waypoint: {reverseCharMap[normalisedWaypoint]}, Frequency: {frequency}, Distance: {distance}"
            );
            lastWaypointValue = rawWaypoint;
        }
        return distance;
    }
}
