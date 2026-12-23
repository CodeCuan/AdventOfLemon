using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.Extensions;

namespace AdventOfLemon.Advent2025;

[Puzzle(2025, 7, "Tachyon Beam")]
public class Day07TachyonBeam : Puzzle
{
    public int splits = 0;

    public override object? PartOne() => ProcessMultiBeam(AdventData2025.Day7TachyonMap);

    public override object? PartTwo() => ProcessBeamTimelines(AdventData2025.Day7TachyonMap);

    public int ProcessMultiBeam(string input)
    {
        splits = 0;
        var data = DataParser.ParseDataIntoString(input);
        HashSet<int> activeBeam = [data.First().IndexOf('S')];
        foreach (var dataLine in data.Skip(1))
        {
            activeBeam = ProcessMultiBeam(activeBeam, dataLine);
        }
        return splits;
    }

    public HashSet<int> ProcessMultiBeam(HashSet<int> beams, List<char> dataLine)
    {
        HashSet<int> newBeamCollection = new HashSet<int>();
        foreach (var beam in beams)
        {
            var isSplit = dataLine[beam] == '^';
            IEnumerable<int> newBeams = isSplit ? [beam + 1, beam - 1] : [beam];
            newBeamCollection.AddRange(newBeams);
            if (isSplit)
                splits++;
        }
        return newBeamCollection;
    }

    public long ProcessBeamTimelines(string input)
    {
        var data = DataParser.ParseDataIntoString(input);
        Dictionary<int, long> activeBeam = new() { { data.First().IndexOf('S'), 1 } };
        foreach (var dataLine in data.Skip(1))
        {
            activeBeam = ProcessTimelines(activeBeam, dataLine);
        }
        var timelines = activeBeam.Values.Sum();
        return timelines;
    }

    public Dictionary<int, long> ProcessTimelines(
        Dictionary<int, long> beamTimelines,
        List<char> dataLine
    )
    {
        Dictionary<int, long> newTimelines = new();
        foreach (var timeline in beamTimelines)
        {
            IEnumerable<int> newBeams =
                dataLine[timeline.Key] == '^'
                    ? [timeline.Key + 1, timeline.Key - 1]
                    : [timeline.Key];
            newTimelines.AddOrIncrement(newBeams, timeline.Value);
        }
        return newTimelines;
    }
}
