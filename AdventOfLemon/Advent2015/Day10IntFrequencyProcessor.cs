using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventOfLemon.Framework;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 10, "Int Frequency Processor")]
public class Day10IntFrequencyProcessor : Puzzle
{
    private const string Input = "1113222113";

    public override object? PartOne() => ProcessRepeatedly(Input, 40).Length;

    public override object? PartTwo() => ProcessRepeatedly(Input, 50).Length;

    public string ProcessRepeatedly(string input, int times)
    {
        for (int i = 0; i < times; i++)
        {
            input = ProcessString(input);
        }
        return input;
    }

    public string ProcessString(string input)
    {
        var output = new StringBuilder();
        char currentChar = input[0];
        int currentCount = 1;
        foreach (var ch in input.Skip(1))
        {
            if (ch != currentChar)
            {
                output.Append(currentCount).Append(currentChar);
                currentChar = ch;
                currentCount = 1;
            }
            else
            {
                currentCount++;
            }
        }
        output.Append(currentCount).Append(currentChar);
        return output.ToString();
    }
}
