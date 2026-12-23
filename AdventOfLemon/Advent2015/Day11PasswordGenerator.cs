using System.Text.RegularExpressions;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2015
{
    [Puzzle(2015, 11, "Password Generator")]
    public class Day11PasswordGenerator : Puzzle
    {
        private const string CurrentPassword = "hxbxwxba";

        public override object? PartOne() => GetNextPassword(CurrentPassword);

        public override object? PartTwo() => GetNextPassword(GetNextPassword(CurrentPassword));

        public string GetNextPassword(string input)
        {
            var passwordChars = input.ToCharArray();
            while (true)
            {
                input = IncrementPassword(input);
                if (PasswordIsValid(input))
                    return input;
            }
        }

        private static Regex DoubleLetterRegex = new(
            @"([a-z])\1.*([a-z])\2",
            RegexOptions.Compiled
        );
        private static Regex vowelRegex = new(@"[iol]", RegexOptions.Compiled);

        private bool PasswordIsValid(string input)
        {
            if (!DoubleLetterRegex.IsMatch(input) || vowelRegex.IsMatch(input))
                return false;
            List<int> letterChain = [];
            foreach (var c in input)
            {
                if (letterChain.Count == 0 || letterChain.Last() + 1 == c)
                {
                    letterChain.Add(c);
                    if (letterChain.Count >= 3)
                        return true;
                }
                else
                {
                    letterChain = [c];
                }
            }
            return false;
        }

        private string IncrementPassword(string input)
        {
            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (input[i] == 'z')
                {
                    input = input.Substring(0, i) + 'a' + input.Substring(i + 1);
                }
                else
                {
                    input = input.Substring(0, i) + (char)(input[i] + 1) + input.Substring(i + 1);
                    break;
                }
            }
            return input;
        }
    }
}
