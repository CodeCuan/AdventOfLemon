using System.Diagnostics;

namespace AdventOfLemon.Framework;

public interface IPuzzleLog
{
    /// <summary>Check this before building expensive messages for <see cref="Debug"/>.</summary>
    bool IsDebugEnabled { get; }

    /// <summary>Always shown.</summary>
    void Info(string message);

    /// <summary>Only shown with --verbose.</summary>
    void Debug(string message);
}

public static class PuzzleLogExtensions
{
    /// <summary>Debug logs how long a step took: <c>using (Log.Time("parse")) { ... }</c></summary>
    public static IDisposable? Time(this IPuzzleLog log, string label)
    {
        return log.IsDebugEnabled ? new TimedStep(log, label) : null;
    }

    private sealed class TimedStep(IPuzzleLog log, string label) : IDisposable
    {
        private readonly long start = Stopwatch.GetTimestamp();

        public void Dispose()
        {
            log.Debug($"{label}: {Format.Duration(Stopwatch.GetElapsedTime(start))}");
        }
    }
}

/// <summary>Discards everything.</summary>
public sealed class NullPuzzleLog : IPuzzleLog
{
    public static readonly NullPuzzleLog Instance = new();

    private NullPuzzleLog() { }

    public bool IsDebugEnabled => false;

    public void Info(string message) { }

    public void Debug(string message) { }
}

/// <summary>Writes messages indented, so they sit under the puzzle's heading.</summary>
public sealed class TextPuzzleLog(TextWriter output, bool verbose) : IPuzzleLog
{
    public bool IsDebugEnabled => verbose;

    public void Info(string message) => output.WriteLine($"    {message}");

    public void Debug(string message)
    {
        if (verbose)
            Info(message);
    }
}
