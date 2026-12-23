namespace AdventOfLemon.Framework;

/// <summary>The command line could not be understood.</summary>
public class UsageException(string message) : Exception(message);

public sealed record RunOptions
{
    public const string Usage = """
        Usage: dotnet run -- [all | <year> [<day>]] [options]

          (no arguments)    run the latest day
          --part <1|2>      run only one part
          --repeat <n>      run each part n times and show timing stats
          --verbose         show debug logs
          --list            list the matching solutions without running them
          --help            show this
        """;

    public bool All { get; init; }
    public int? Year { get; init; }
    public int? Day { get; init; }
    public int? Part { get; init; }
    public int Repeat { get; init; } = 1;
    public bool Verbose { get; init; }
    public bool List { get; init; }
    public bool Help { get; init; }

    public static RunOptions Parse(IReadOnlyList<string> args)
    {
        var options = new RunOptions();
        for (int i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            options = arg switch
            {
                "--part" => options with { Part = Number(arg, Next(), 1, 2) },
                "--repeat" => options with { Repeat = Number(arg, Next(), 1, int.MaxValue) },
                "--verbose" => options with { Verbose = true },
                "--list" => options with { List = true },
                "--help" => options with { Help = true },
                "all" => options with { All = true },
                _ when arg.StartsWith('-') => throw new UsageException($"Unknown option '{arg}'."),
                _ when options.Year is null => options with { Year = Number("year", arg, 1, 9999) },
                _ when options.Day is null => options with { Day = Number("day", arg, 1, 25) },
                _ => throw new UsageException($"Unexpected argument '{arg}'."),
            };

            string? Next() => ++i < args.Count ? args[i] : null;
        }

        if (options.All && options.Year is not null)
            throw new UsageException("Use either 'all' or a year, not both.");
        return options;
    }

    private static int Number(string name, string? text, int min, int max)
    {
        if (int.TryParse(text, out var value) && value >= min && value <= max)
            return value;
        var range = max == int.MaxValue ? $"{min} or more" : $"from {min} to {max}";
        throw new UsageException($"{name} should be a whole number {range}, not '{text}'.");
    }
}
