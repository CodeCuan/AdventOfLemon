using System.Reflection;

namespace AdventOfLemon.Framework;

public sealed record PuzzleInfo(int Year, int Day, string Title, Func<IPuzzle> Create);

/// <summary>Finds solutions by their <see cref="PuzzleAttribute"/>.</summary>
public sealed class PuzzleCatalog
{
    /// <summary>Every solution, oldest first.</summary>
    public IReadOnlyList<PuzzleInfo> All { get; }

    public PuzzleCatalog(IEnumerable<PuzzleInfo> puzzles)
    {
        All = [.. puzzles.OrderBy(p => p.Year).ThenBy(p => p.Day).ThenBy(p => p.Title)];
    }

    public static PuzzleCatalog FromAssembly(Assembly assembly)
    {
        return new PuzzleCatalog(
            assembly
                .GetTypes()
                .Where(type => type.IsAssignableTo(typeof(IPuzzle)) && !type.IsAbstract)
                .Select(Describe)
        );
    }

    /// <summary>The solutions for a year or a single day of it.</summary>
    public IReadOnlyList<PuzzleInfo> Find(int year, int? day = null)
    {
        return [.. All.Where(p => p.Year == year && (day is null || p.Day == day))];
    }

    /// <summary>The solutions for the most recent day.</summary>
    public IReadOnlyList<PuzzleInfo> Latest()
    {
        return All.Count == 0 ? [] : Find(All[^1].Year, All[^1].Day);
    }

    private static PuzzleInfo Describe(Type type)
    {
        var attribute =
            type.GetCustomAttribute<PuzzleAttribute>()
            ?? throw new InvalidOperationException(
                $"{type.Name} needs a [Puzzle(year, day, \"title\")] attribute."
            );
        return new PuzzleInfo(attribute.Year, attribute.Day, attribute.Title, () => Create(type));
    }

    private static IPuzzle Create(Type type)
    {
        // Without DoNotWrapExceptions, a missing input read in a constructor would be hidden
        // inside a TargetInvocationException.
        const BindingFlags flags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.DoNotWrapExceptions;
        return (IPuzzle)Activator.CreateInstance(type, flags, null, null, null)!;
    }
}
