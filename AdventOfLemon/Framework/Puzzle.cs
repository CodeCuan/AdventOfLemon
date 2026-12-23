namespace AdventOfLemon.Framework;

/// <summary>
/// Base class for solutions. Override the parts that are solved. The runner creates a new instance
/// for every part it runs, so parts cannot rely on state left behind by each other.
/// </summary>
public abstract class Puzzle : IPuzzle
{
    /// <summary>Silent unless the runner replaces it, so tests can construct solutions directly.</summary>
    public IPuzzleLog Log { get; set; } = NullPuzzleLog.Instance;

    public virtual object? PartOne() => null;

    public virtual object? PartTwo() => null;
}
