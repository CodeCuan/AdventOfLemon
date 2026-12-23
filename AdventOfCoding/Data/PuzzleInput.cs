using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace AdventOfCoding.Data;

/// <summary>
/// Loads puzzle inputs from PuzzleInputs/{year}/. The files are gitignored, so any of them may
/// be absent; that only matters when a solution asks for one.
/// </summary>
public static class PuzzleInput
{
    private const string InputDirectory = "PuzzleInputs";

    // Some solutions read their input in hot loops (e.g. 2015 day 22), so only hit the disk once.
    private static readonly ConcurrentDictionary<string, string> Cache = new();

    /// <summary>Reads {name}.txt, where name defaults to the calling property's name.</summary>
    public static string ReadText(int year, [CallerMemberName] string name = "")
    {
        return ReadFile(year, $"{name}.txt");
    }

    /// <summary>Reads {name}.txt as a single whole number.</summary>
    public static int ReadInt(int year, [CallerMemberName] string name = "")
    {
        var text = ReadText(year, name);
        return int.TryParse(text, out var value)
            ? value
            : throw new PuzzleInputException(
                $"Puzzle input '{InputDirectory}/{year}/{name}.txt' should contain a single whole number."
            );
    }

    /// <summary>Reads a file by its full name, without any trailing newlines.</summary>
    public static string ReadFile(int year, string fileName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            InputDirectory,
            year.ToString(),
            fileName
        );
        return Cache.GetOrAdd(path, p => Load(p, year, fileName));
    }

    private static string Load(string path, int year, string fileName)
    {
        var text = File.Exists(path) ? File.ReadAllText(path).TrimEnd('\r', '\n') : null;
        if (!string.IsNullOrWhiteSpace(text))
            return text;

        throw new PuzzleInputException(
            $"""
            Puzzle input '{fileName}' for {year} is {(text is null ? "missing" : "empty")}.
              Save your input as: AdventOfCoding/{InputDirectory}/{year}/{fileName}
              Then rebuild, so it is copied to: {path}
              Inputs are gitignored, so they are never part of a fresh clone. Get yours from https://adventofcode.com/{year}
            """
        );
    }
}
