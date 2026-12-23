using AdventOfCoding.Data;

namespace AdventOfCoding.Test;

public class PuzzleInputTests
{
    // Year 1 never has inputs, so these behave the same whether or not real data is present.
    private const int Year = 1;

    private static void WriteInput(string fileName, string content)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "PuzzleInputs", Year.ToString());
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, fileName), content);
    }

    [Fact]
    public void MissingFile_SaysWhichFileToAdd()
    {
        var ex = Assert.Throws<PuzzleInputException>(() => PuzzleInput.ReadText(Year, "Nope"));

        Assert.Contains("missing", ex.Message);
        Assert.Contains("AdventOfCoding/PuzzleInputs/1/Nope.txt", ex.Message);
    }

    [Fact]
    public void EmptyFile_IsReported()
    {
        WriteInput("Empty.txt", "\n");

        var ex = Assert.Throws<PuzzleInputException>(() => PuzzleInput.ReadText(Year, "Empty"));

        Assert.Contains("empty", ex.Message);
    }

    [Fact]
    public void ReadText_OnlyTrimsTrailingNewlines()
    {
        WriteInput("Text.txt", "  a b \r\nc  \r\n");

        Assert.Equal("  a b \r\nc  ", PuzzleInput.ReadText(Year, "Text"));
    }

    [Fact]
    public void ReadInt_ParsesNumbersAndRejectsOtherText()
    {
        WriteInput("Number.txt", "42\n");
        WriteInput("NotNumber.txt", "forty two");

        Assert.Equal(42, PuzzleInput.ReadInt(Year, "Number"));
        Assert.Throws<PuzzleInputException>(() => PuzzleInput.ReadInt(Year, "NotNumber"));
    }
}
