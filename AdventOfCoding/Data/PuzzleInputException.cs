namespace AdventOfCoding.Data;

/// <summary>A puzzle input file is missing, empty or malformed.</summary>
public class PuzzleInputException(string message) : Exception(message);
