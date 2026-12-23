namespace AdventOfCoding.Data;

/// <summary>Each property reads PuzzleInputs/2024/{property name}.txt.</summary>
public static class AdventData2024
{
    public static string PuzzleOneCoordinates => PuzzleInput.ReadText(2024);
    public static string PuzzleTwoReportData => PuzzleInput.ReadText(2024);
    public static string PuzzleThreeCorruptData => PuzzleInput.ReadText(2024);
    public static string PuzzleFourWordSearch => PuzzleInput.ReadText(2024);
}
