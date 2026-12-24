using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities.Extensions;

namespace AdventOfLemon.Advent2026;

[Puzzle(2026, 5, "Microwave")]
public class Day5Microwave : Puzzle
{
    private static string Input => AdventData2026.Day5SampleData;
    private static int MaxValue = 9999;

    private List<MButton> ParseInput(string input)
    {
        var buttons = input
            .Split(['[', ']', ' '], StringSplitOptions.RemoveEmptyEntries)
            .Select(buttonText => new MButton(buttonText))
            .ToList();
        return buttons;
    }

    public override object? PartOne() => ThreeNumberCombinations(Input);

    public override object? PartTwo() => UnlimitedCombinations(Input);

    public int ThreeNumberCombinations(string input)
    {
        var buttons = ParseInput(input);
        Log.Info($"Buttons: {string.Join(", ", buttons)}");
        HashSet<int> baseList = PressButtons(buttons, null);
        Log.Info($"Base list: {string.Join(", ", baseList)}");
        HashSet<int> compareList = baseList;
        for (int i = 0; i < 2; i++)
        {
            compareList = PressButtons(buttons, baseList);
            baseList.UnionWith(compareList);
        }
        Log.Debug($"Found values: {string.Join(", ", baseList)}");
        return baseList.Sum();
    }

    public int UnlimitedCombinations(string input)
    {
        var buttons = ParseInput(input);
        Log.Info($"Buttons: {string.Join(", ", buttons)}");
        HashSet<int> baseList = PressButtons(buttons, null);
        Log.Info($"Base list: {string.Join(", ", baseList)}");
        HashSet<int> compareList = baseList;
        for (int i = 0; i < 100; i++)
        {
            compareList = PressButtons(buttons, baseList);
            var strippedCompareList = compareList.Where(v => !baseList.Contains(v)).ToHashSet();
            if (strippedCompareList.Count == 0)
            {
                Log.Info($"No new values found after {i + 1} iterations, stopping.");
                break;
            }
            Log.Debug(
                $"Iteration {i + 1}: Found new values: {string.Join(", ", strippedCompareList)}"
            );
            baseList.UnionWith(strippedCompareList);
            compareList = strippedCompareList;
        }
        Log.Debug($"Found values: {string.Join(", ", baseList)}");
        return baseList.Sum();
    }

    private HashSet<int> PressButtons(List<MButton> buttons, HashSet<int>? foundValues)
    {
        HashSet<int> valuesToAdd = [];

        if (foundValues == null || foundValues.Count == 0) // initialise with numbers only
        {
            valuesToAdd.AddRange(
                buttons
                    .Where(b => b.Type == MButton.ButtonType.Append && b.NumberOne != 0)
                    .Select(b => b.NumberOne)
            );
            valuesToAdd.AddRange(
                buttons
                    .Where(b => b.Type == MButton.ButtonType.Translate && b.NumberOne == 0)
                    .Select(b => b.NumberTwo)
            );
            return valuesToAdd;
        }
        foreach (var button in buttons)
        foreach (var foundValue in foundValues)
            if (button.TryAddTo(foundValue, out int newValue) && !foundValues.Contains(newValue))
                valuesToAdd.Add(newValue);
        return valuesToAdd;
    }

    private class MButton
    {
        public override string ToString()
        {
            if (Type == ButtonType.Translate)
                return $"{Type} {NumberOne}->{NumberTwo}";
            return $"{Type} {NumberOne} {NumberTwo}".Trim();
        }

        public enum ButtonType
        {
            Append,
            Divide,
            Multiply,
            Translate,
            Octal,
            Backspace,
        }

        public ButtonType Type { get; set; }
        public int NumberOne = 0;
        public int NumberTwo = 0;

        public MButton(string label)
        {
            Type = GetType(label);
            switch (Type)
            {
                case ButtonType.Append:
                    NumberOne = int.Parse(label);
                    break;
                case ButtonType.Divide:
                    NumberOne = int.Parse(label.TrimStart('/'));
                    break;
                case ButtonType.Multiply:
                    NumberOne = int.Parse(label.TrimStart('*'));
                    break;
                case ButtonType.Translate:
                    NumberOne = int.Parse(label[..label.IndexOf("->")]);
                    NumberTwo = int.Parse(label[(label.IndexOf("->") + 2)..]);
                    break;
            }
        }

        private static ButtonType GetType(string label)
        {
            if (label == "bksp")
                return ButtonType.Backspace;
            if (label == "oct")
                return ButtonType.Octal;
            if (label.StartsWith("/"))
                return ButtonType.Divide;
            if (label.StartsWith("*"))
                return ButtonType.Multiply;
            if (label.Contains("->"))
                return ButtonType.Translate;
            return ButtonType.Append;
        }

        internal bool TryAddTo(int baseValue, out int newValue)
        {
            switch (Type)
            {
                case ButtonType.Append:
                    newValue = int.Parse(baseValue.ToString() + NumberOne.ToString());
                    return newValue <= MaxValue;
                case ButtonType.Divide:
                    newValue = baseValue / NumberOne;
                    return true;
                case ButtonType.Multiply:
                    newValue = baseValue * NumberOne;
                    return newValue <= MaxValue;
                case ButtonType.Translate:
                    var foundStr = baseValue.ToString();
                    var translatedStr = foundStr.Replace(
                        NumberOne.ToString(),
                        NumberTwo.ToString()
                    );
                    newValue = int.Parse(translatedStr);
                    return newValue != baseValue;
                case ButtonType.Octal:
                    var octalStr = Convert.ToString(baseValue, 8);
                    newValue = int.Parse(octalStr);
                    return newValue <= MaxValue;
                case ButtonType.Backspace:
                    if (baseValue < 10)
                    {
                        newValue = 0;
                        return false;
                    }
                    var backspaceStr = baseValue.ToString();
                    newValue = int.Parse(backspaceStr[..^1]);
                    return true;
                default:
                    throw new NotImplementedException($"Button type {Type} not implemented");
            }
        }
    }
}
