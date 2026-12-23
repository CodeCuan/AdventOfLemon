using AdventOfLemon.Data;

namespace AdventOfLemon.Framework;

/// <param name="brief">Shorten missing input help to one line, for runs of many puzzles.</param>
public sealed class ConsoleReporter(TextWriter output, bool brief = false)
{
    private const int SlowestCount = 5;

    public void List(IEnumerable<PuzzleInfo> puzzles)
    {
        foreach (var puzzle in puzzles)
            output.WriteLine(Describe(puzzle));
    }

    public void Heading(PuzzleInfo puzzle) => output.WriteLine(Describe(puzzle));

    public void Part(PartResult result)
    {
        var label = $"  Part {result.Part}   ";
        switch (result.Status)
        {
            case PartStatus.NotSolved:
                output.WriteLine($"{label}not solved");
                break;
            case PartStatus.Failed:
                // A missing input explains itself; anything else is a bug that needs a stack trace.
                var error =
                    result.Error is PuzzleInputException
                        ? result.Error.Message
                        : result.Error?.ToString();
                if (brief && result.Error is PuzzleInputException)
                    error = error?.ReplaceLineEndings("\n").Split('\n')[0];
                output.WriteLine($"{label}FAILED: {error}");
                break;
            default:
                output.WriteLine(
                    $"{label}{result.Answer, -20} {Format.Duration(result.Median), 12} {Format.Bytes(result.AllocatedBytes), 9}"
                );
                if (result.Times.Count > 1)
                    output.WriteLine(
                        $"           median of {result.Times.Count} runs: first {Format.Duration(result.Times[0])}, min {Format.Duration(result.Times.Min())}, max {Format.Duration(result.Times.Max())}"
                    );
                break;
        }
    }

    public void Summary(IReadOnlyList<PartResult> results)
    {
        var solved = results.Where(r => r.Status == PartStatus.Solved).ToList();
        var failed = results.Count(r => r.Status == PartStatus.Failed);
        var total = solved.Aggregate(TimeSpan.Zero, (sum, r) => sum + r.Median);

        output.WriteLine();
        output.WriteLine($"{solved.Count} solved, {failed} failed, {Format.Duration(total)} total");
        output.WriteLine("Slowest:");
        foreach (var result in solved.OrderByDescending(r => r.Median).Take(SlowestCount))
            output.WriteLine(
                $"  {Format.Duration(result.Median), 12}   {Describe(result.Puzzle)}, part {result.Part}"
            );
    }

    private static string Describe(PuzzleInfo puzzle)
    {
        return $"{puzzle.Year} Day {puzzle.Day} - {puzzle.Title}";
    }
}
