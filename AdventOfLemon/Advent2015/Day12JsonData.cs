using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using Newtonsoft.Json.Linq;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 12, "JSON Data")]
public class Day12JsonData : Puzzle
{
    public override object? PartOne() => CountNumbers("Day12JsonData.json", false);

    public override object? PartTwo() => CountNumbers("Day12JsonData.json", true);

    public int CountNumbers(string fileName, bool checkRed)
    {
        var json = DataReader.ReadJToken(fileName, 2015);
        return CountNumbersInNode(json, checkRed);
    }

    public int CountNumbersInNode(JToken json, bool checkRed)
    {
        switch (json.Type)
        {
            case JTokenType.Integer:
                return json.Value<int>();
            case JTokenType.Object:
                if (checkRed && IsRedObject((JObject)json))
                    return 0;
                return json.Children().Sum(jt => CountNumbersInNode(jt, checkRed));
            case JTokenType.Array:
            case JTokenType.Property:
                return json.Children().Sum(jt => CountNumbersInNode(jt, checkRed));
            default:
                return 0;
        }
    }

    public bool IsRedObject(JObject obj)
    {
        foreach (var property in obj.Properties())
        {
            if (property.Value.Type == JTokenType.String && property.Value.Value<string>() == "red")
            {
                return true;
            }
        }
        return false;
    }
}
