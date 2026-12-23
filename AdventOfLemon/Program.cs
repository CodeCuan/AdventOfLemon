using AdventOfLemon.Advent2026;
using AdventOfLemon.Data;

try
{
    Day1Crates solution = new();
    await solution.Main();
}
catch (PuzzleInputException ex)
{
    Console.Error.WriteLine(ex.Message);
    Environment.ExitCode = 1;
}
