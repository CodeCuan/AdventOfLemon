# AdventOfLemon

[Advent of Code](https://adventofcode.com) solutions for 2015, 2024 and 2025. Pick the day to run in `AdventOfLemon/Program.cs`.

## Puzzle inputs

Advent of Code asks people not to share puzzle inputs, so `AdventOfLemon/PuzzleInputs/` is gitignored. The code builds and the tests pass without it; running a day whose input is missing tells you which file to add.

- Files live at `AdventOfLemon/PuzzleInputs/{year}/{name}.txt`, where `{name}` is the property in `AdventOfLemon/Data/AdventData{year}.cs`.
- To add an input, add a property there (`public static string Day1Foo => PuzzleInput.ReadText(2015);`) and save the matching file.
- To convert the old `AdventData{year}.cs` constants from DummyConsoleApp, run `tools/Import-LegacyData.ps1 <old Data folder>`.
