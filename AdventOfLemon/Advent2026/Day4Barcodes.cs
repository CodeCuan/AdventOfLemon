using System.Text.RegularExpressions;
using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2026;

public abstract class Day4BarcodesBase : Puzzle
{
    public override object? PartOne()
    {
        return CountBarcodes(AdventData2026.Day4SampleData);
    }

    public override object? PartTwo()
    {
        return CountBarcodeJoined(AdventData2026.Day4SampleData);
    }

    public int CountBarcodes(string lines)
    {
        return DataParser.SplitLines(lines).Select(line => CountBarcode(line)).Sum();
    }

    public int CountBarcodeJoined(string lines)
    {
        return CountBarcode(string.Concat(DataParser.SplitLines(lines)), true);
    }

    public abstract int CountBarcode(string line, bool logChunk = false);
}

[Puzzle(2026, 4, "BarcodesHuman")]
public class Day4BarcodesHuman : Day4BarcodesBase
{
    public override int CountBarcode(string line, bool logChunk = false)
    {
        for (int i = 1; i < line.Length; i++)
        {
            var chunks = line.Chunk(i);
            if (ChunksMatch(chunks, logChunk))
                return i;
        }
        return line.Length;
    }

    private bool ChunksMatch(IEnumerable<char[]> chunks, bool logChunk = false)
    {
        char[]? chunkMask = null;
        foreach (var chunk in chunks)
        {
            if (chunkMask == null)
            {
                chunkMask = chunk;
                continue;
            }
            if (!ChunkMatchesMask(chunk, chunkMask))
                return false;
        }
        if (logChunk)
            Log.Info($"Chunk mask: {string.Join("", chunkMask ?? [])}");
        return true;
    }

    private bool ChunkMatchesMask(char[] chunk, char[] chunkMask)
    {
        for (int i = 0; i < chunk.Length; i++)
        {
            if (chunk[i] == '?')
                continue;
            if (chunkMask[i] == '?')
            {
                chunkMask[i] = chunk[i];
                continue;
            }
            if (chunk[i] != chunkMask[i])
                return false;
        }
        return true;
    }
}

[Puzzle(2026, 4, "BarcodesRegex")]
public class Day4BarcodesRegex : Day4BarcodesBase
{
    public override int CountBarcode(string line, bool _ = false)
    {
        // Looks for a colour with a different colour some multiple of the mask length after it.
        var length = Enumerable
            .Range(1, line.Length)
            .First(n => !Regex.IsMatch(line, $@"(?=([^?]))(.{{{n}}})+(?!\1)[^?]"));
        return length;
    }
}

[Puzzle(2026, 4, "BarcodesLinq")]
public class Day4BarcodesLinq : Day4BarcodesBase
{
    public override int CountBarcode(string line, bool _ = false)
    {
        var length = Enumerable
            .Range(1, line.Length)
            .First(p =>
                Enumerable
                    .Range(0, p)
                    .All(r => line.Where((c, i) => i % p == r && c != '?').Distinct().Count() < 2)
            );
        return length;
    }
}
