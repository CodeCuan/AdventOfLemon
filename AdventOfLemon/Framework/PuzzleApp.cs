namespace AdventOfLemon.Framework;

/// <summary>Ties the command line, catalog, runner and reporter together.</summary>
public static class PuzzleApp
{
    /// <returns>The process exit code: 1 if any part failed or nothing could be run.</returns>
    public static int Run(
        IReadOnlyList<string> args,
        PuzzleCatalog catalog,
        TextWriter output,
        TextWriter error
    )
    {
        RunOptions options;
        try
        {
            options = RunOptions.Parse(args);
        }
        catch (UsageException ex)
        {
            error.WriteLine(ex.Message);
            error.WriteLine(RunOptions.Usage);
            return 1;
        }

        if (options.Help)
        {
            output.WriteLine(RunOptions.Usage);
            return 0;
        }

        var puzzles = Select(options, catalog);
        if (puzzles.Count == 0)
        {
            error.WriteLine("No matching solutions. Use --list to see what there is.");
            return 1;
        }

        var reporter = new ConsoleReporter(output, brief: puzzles.Count > 1);
        if (options.List)
        {
            reporter.List(puzzles);
            return 0;
        }

        var runner = new PuzzleRunner(new TextPuzzleLog(output, options.Verbose));
        int[] parts = options.Part is { } part ? [part] : [1, 2];
        List<PartResult> results = [];
        foreach (var puzzle in puzzles)
        {
            reporter.Heading(puzzle);
            foreach (var partNumber in parts)
            {
                var result = runner.Run(puzzle, partNumber, options.Repeat);
                reporter.Part(result);
                results.Add(result);
            }
        }

        if (puzzles.Count > 1)
            reporter.Summary(results);
        return results.Any(r => r.Status == PartStatus.Failed) ? 1 : 0;
    }

    private static IReadOnlyList<PuzzleInfo> Select(RunOptions options, PuzzleCatalog catalog)
    {
        if (options.Year is { } year)
            return catalog.Find(year, options.Day);
        // A bare --list is for finding out what there is, so it is not limited to the latest day.
        return options.All || options.List ? catalog.All : catalog.Latest();
    }
}
