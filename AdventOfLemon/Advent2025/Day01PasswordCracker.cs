using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2025;

[Puzzle(2025, 1, "Password Cracker")]
public class Day01PasswordCracker : Puzzle
{
    const int startingPos = 50;

    public override object? PartOne() => CrackPasswords(LoadCodes());

    public override object? PartTwo() => CrackPasswordsAdvanced(LoadCodes());

    private static List<string> LoadCodes() =>
        DataParser.SplitLines(AdventData2025.Day1Rotations, true);

    public int CrackPasswords(List<string> codes)
    {
        int password = 0;
        int position = startingPos;
        foreach (var code in codes)
        {
            var direction = code[0];
            var steps = int.Parse(code.Substring(1));
            if (direction == 'l')
                position -= steps;
            else
                position += steps;

            position = (position + 100) % 100;
            if (position == 0)
                password++;
        }
        return password;
    }

    public int CrackPasswordsAdvanced(List<string> codes)
    {
        int password = 0;
        int position = startingPos;
        foreach (var code in codes)
        {
            var direction = code[0];
            var steps = int.Parse(code.Substring(1));
            password += AdjustLargeRotation(ref steps);
            var positionWasZero = position == 0;
            position = direction == 'l' ? position - steps : position + steps;

            if (!positionWasZero && (Math.Abs(position) >= 100 || position <= 0))
                password++;

            position = (position + 100) % 100;
        }
        return password;
    }

    private static int AdjustLargeRotation(ref int rotation)
    {
        var turns = Math.Abs(rotation / 100);
        rotation = rotation % 100;
        return turns;
    }
}
