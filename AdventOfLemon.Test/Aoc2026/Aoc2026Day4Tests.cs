using AdventOfLemon.Advent2026;
using AdventOfLemon.Test.Framework;
using Xunit.Abstractions;

namespace AdventOfLemon.Test.Aoc2026;

public class Aoc2026Day4Tests(ITestOutputHelper output)
{
    [Fact]
    public void CountBarcodes_AllLines_ReturnsTotal()
    {
        const string barcodes = """
            rgbrgbrgbr
            ?rv
            o??v???y
            ??bg?v??
            ??b?????
            ???
            """;
        var sut = new Day4BarcodesHuman { Log = new TestPuzzleLog(output) };
        Assert.Equal(16, sut.CountBarcodes(barcodes));
    }

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void CountBarcode_ReturnsLineCount(string barcode, int expectedCount)
    {
        var sut = new Day4BarcodesHuman { Log = new TestPuzzleLog(output) };
        Assert.Equal(expectedCount, sut.CountBarcode(barcode));
    }

    [Fact]
    public void CountBarcodeJoined_ReturnsJoinedCount()
    {
        const string barcodes = """
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """;
        var sut = new Day4BarcodesHuman { Log = new TestPuzzleLog(output) };
        Assert.Equal(16, sut.CountBarcodeJoined(barcodes));
    }
}
