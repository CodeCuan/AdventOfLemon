# AdventOfLemon

[Advent of Code](https://adventofcode.com) solutions for 2015, 2024, 2025 and 2026.

## Running

From the `AdventOfLemon/` project folder:

| Command | Runs |
|---|---|
| `dotnet run` | the latest day |
| `dotnet run -- 2025 8` | one day |
| `dotnet run -- 2025` | a year |
| `dotnet run -- all` | everything |

Add `--part 2` for one part, `--repeat 20` for timing stats, `--verbose` for debug logs or `--list` to only list the solutions. Use `-c Release` (before the `--`) when the timings matter.

Each part reports its answer, time and allocated memory. Times include constructing the solution, and the first run includes JIT and reading the input. `--verbose` slows things down, so don't trust timings taken with it.

## Adding a solution

```csharp
[Puzzle(2026, 2, "Title")]
public class Day02Title : Puzzle
{
    public override object? PartOne() => Solve(AdventData2026.Day2SampleData);
}
```

That is all the registration there is. Leave out `PartTwo` until it is solved. Each part runs on a new instance, so parts can't share state.

Use `Log.Info` for messages that should always show and `Log.Debug` for `--verbose` ones. `using (Log.Time("parse")) { ... }` debug logs how long a step took. `Log` is silent in tests unless set to a `TestPuzzleLog`, and is not set yet in constructors.

## Puzzle inputs

Advent of Code asks people not to share puzzle inputs, so `AdventOfLemon/PuzzleInputs/` is gitignored. The code builds and the tests pass without it; running a day whose input is missing tells you which file to add.

- Files live at `AdventOfLemon/PuzzleInputs/{year}/{name}.txt`, where `{name}` is the property in `AdventOfLemon/Data/AdventData{year}.cs`.
- To add an input, add a property there (`public static string Day1Foo => PuzzleInput.ReadText(2015);`) and save the matching file.
- To convert the old `AdventData{year}.cs` constants from DummyConsoleApp, run `tools/Import-LegacyData.ps1 <old Data folder>`.
