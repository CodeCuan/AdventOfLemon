using System.Security.Cryptography;
using System.Text;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 4, "MD5 Hashes")]
public class Day04Md5Hash : Puzzle
{
    private const string Input = "yzbqklnj";

    public override object? PartOne() => FindLowestNumberWithMd5Zeros(Input, 5);

    public override object? PartTwo() => FindLowestNumberWithMd5Zeros(Input, 6);

    public int FindLowestNumberWithMd5Zeros(string key, int zeroes)
    {
        int number = 0;
        while (true)
        {
            var testString = $"{key}{number}";
            if (Md5HasZeros(testString, zeroes))
                return number;
            number++;
        }
    }

    public static bool Md5HasZeros(string input, int zeroCount = 5)
    {
        byte[] inputBytes = Encoding.UTF8.GetBytes(input);
        byte[] hashBytes = MD5.HashData(inputBytes);

        foreach (var character in hashBytes.SelectMany(hb => hb.ToString("x2")).Take(zeroCount))
        {
            if (character != '0')
                return false;
        }

        return true;
    }
}
