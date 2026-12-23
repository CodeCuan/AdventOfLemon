using AdventOfLemon.Data;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Test.Framework;

public class PuzzleAppTests
{
    private class FakePuzzle : Puzzle
    {
        private int calls;

        public override object? PartOne()
        {
            Log.Info("info message");
            Log.Debug("debug message");
            using (Log.Time("timed step")) { }
            return $"calls={++calls}";
        }
    }

    private class BrokenPuzzle : Puzzle
    {
        public override object? PartOne() => throw new InvalidOperationException("boom");

        public override object? PartTwo() =>
            throw new PuzzleInputException("no input\nhow to add it");
    }

    private static readonly PuzzleCatalog Catalog = new([
        new(2001, 2, "Latest", () => new FakePuzzle()),
        new(2001, 1, "Broken", () => new BrokenPuzzle()),
        new(2000, 25, "Oldest", () => new FakePuzzle()),
    ]);

    private static (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = PuzzleApp.Run(args, Catalog, output, error);
        return (exitCode, output.ToString(), error.ToString());
    }

    [Fact]
    public void NoArguments_RunsOnlyTheLatestDay()
    {
        var (exitCode, output, _) = Run();

        Assert.Equal(0, exitCode);
        Assert.Contains("2001 Day 2 - Latest", output);
        Assert.DoesNotContain("Broken", output);
        Assert.DoesNotContain("Oldest", output);
        Assert.Contains("Part 2   not solved", output);
    }

    [Fact]
    public void Failures_AreReportedWithoutStoppingTheRest()
    {
        var (exitCode, output, _) = Run("all");

        Assert.Equal(1, exitCode);
        Assert.Contains("boom", output);
        Assert.Contains("FAILED: no input", output);
        Assert.DoesNotContain("how to add it", output);
        Assert.Contains("how to add it", Run("2001", "1").Output);
        Assert.Contains("2001 Day 2 - Latest", output);
        Assert.Contains("2 solved, 2 failed", output);
    }

    [Fact]
    public void Verbose_ControlsDebugLogs()
    {
        var quiet = Run("2001", "2").Output;
        var verbose = Run("2001", "2", "--verbose").Output;

        Assert.Contains("info message", quiet);
        Assert.DoesNotContain("debug message", quiet);
        Assert.DoesNotContain("timed step", quiet);
        Assert.Contains("debug message", verbose);
        Assert.Contains("timed step: ", verbose);
    }

    [Fact]
    public void Repeat_UsesNewInstancesAndLogsOnce()
    {
        var (_, output, _) = Run("2001", "2", "--part", "1", "--repeat", "3");

        Assert.Contains("calls=1", output);
        Assert.Contains("median of 3 runs", output);
        Assert.Single(output.Split('\n'), line => line.Contains("info message"));
        Assert.DoesNotContain("Part 2", output);
    }

    [Theory]
    [InlineData("--nope")]
    [InlineData("--part", "3")]
    [InlineData("--part")]
    [InlineData("--repeat", "0")]
    [InlineData("2001", "26")]
    [InlineData("all", "2001")]
    [InlineData("1999")]
    public void BadArguments_ExplainAndFail(params string[] args)
    {
        var (exitCode, output, error) = Run(args);

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.NotEmpty(error);
    }

    [Fact]
    public void List_ShowsEverythingOldestFirst()
    {
        var lines = Run("--list")
            .Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(["2000 Day 25 - Oldest", "2001 Day 1 - Broken", "2001 Day 2 - Latest"], lines);
    }

    [Fact]
    public void Median_AveragesTheMiddleOfAnEvenCount()
    {
        TimeSpan[] times = [.. new[] { 9, 1, 3, 5 }.Select(s => TimeSpan.FromSeconds(s))];
        var result = new PartResult(Catalog.All[0], 1, PartStatus.Solved, "", times, 0, null);

        Assert.Equal(TimeSpan.FromSeconds(4), result.Median);
    }

    [Fact]
    public void RealSolutions_AreAllDescribed()
    {
        var catalog = PuzzleCatalog.FromAssembly(typeof(Puzzle).Assembly);

        Assert.NotEmpty(catalog.All);
        Assert.Equal(
            catalog.All.Count,
            catalog.All.Select(p => (p.Year, p.Day, p.Title)).Distinct().Count()
        );
    }
}
