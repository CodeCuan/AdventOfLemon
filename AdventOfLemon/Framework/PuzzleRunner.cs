using System.Diagnostics;
using System.Globalization;

namespace AdventOfLemon.Framework;

public enum PartStatus
{
    Solved,
    NotSolved,
    Failed,
}

/// <param name="Times">One entry per run, in order. The first includes JIT and reading input.</param>
/// <param name="AllocatedBytes">Memory allocated by the last run.</param>
public sealed record PartResult(
    PuzzleInfo Puzzle,
    int Part,
    PartStatus Status,
    string? Answer,
    IReadOnlyList<TimeSpan> Times,
    long AllocatedBytes,
    Exception? Error
)
{
    public TimeSpan Median
    {
        get
        {
            if (Times.Count == 0)
                return TimeSpan.Zero;
            var sorted = Times.Order().ToList();
            var middle = sorted.Count / 2;
            return sorted.Count % 2 == 1
                ? sorted[middle]
                : (sorted[middle - 1] + sorted[middle]) / 2;
        }
    }
}

/// <summary>Runs and measures single parts. Printing the results is left to the caller.</summary>
public sealed class PuzzleRunner(IPuzzleLog log)
{
    /// <summary>
    /// Runs a part on a new instance each time. Construction is timed too, so work done there is
    /// not hidden. Only the first run logs.
    /// </summary>
    public PartResult Run(PuzzleInfo puzzle, int part, int repeat = 1)
    {
        List<TimeSpan> times = [];
        object? answer = null;
        long allocated = 0;
        try
        {
            for (int run = 0; run < repeat; run++)
            {
                var allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
                var start = Stopwatch.GetTimestamp();

                var solution = puzzle.Create();
                solution.Log = run == 0 ? log : NullPuzzleLog.Instance;
                answer = part == 1 ? solution.PartOne() : solution.PartTwo();

                var elapsed = Stopwatch.GetElapsedTime(start);
                allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;
                if (answer is null)
                    return new(puzzle, part, PartStatus.NotSolved, null, [], 0, null);
                times.Add(elapsed);
            }
        }
        catch (Exception ex)
        {
            return new(puzzle, part, PartStatus.Failed, null, times, 0, ex);
        }

        var text = Convert.ToString(answer, CultureInfo.InvariantCulture);
        return new(puzzle, part, PartStatus.Solved, text, times, allocated, null);
    }
}
