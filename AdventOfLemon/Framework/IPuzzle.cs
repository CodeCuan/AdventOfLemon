namespace AdventOfLemon.Framework;

/// <summary>
/// One day's solution. Usually implemented by deriving from <see cref="Puzzle"/> and adding a
/// <see cref="PuzzleAttribute"/>, which is all it takes for the runner to find it.
/// </summary>
public interface IPuzzle
{
    /// <summary>Set by the runner after construction, so it is not available in constructors.</summary>
    IPuzzleLog Log { get; set; }

    /// <summary>Returns the answer, or null if this part is not solved yet.</summary>
    object? PartOne();

    /// <inheritdoc cref="PartOne"/>
    object? PartTwo();
}
