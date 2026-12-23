namespace AdventOfLemon.Framework;

/// <summary>Says which day a solution is for. Several solutions may share a day.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PuzzleAttribute(int year, int day, string title) : Attribute
{
    public int Year { get; } = year;
    public int Day { get; } = day;
    public string Title { get; } = title;
}
