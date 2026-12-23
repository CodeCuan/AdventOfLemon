using AdventOfCoding.Advent2015;
using AdventOfCoding.Data;

try
{
    Day25WeatherMachine solution = new();
    solution.Main();
}
catch (PuzzleInputException ex)
{
    Console.Error.WriteLine(ex.Message);
    Environment.ExitCode = 1;
}
