using System.Text.Json.Nodes;
using AdventOfCoding.Data;
using Newtonsoft.Json.Linq;

namespace AdventOfCoding.Utilities;

public static class DataReader
{
    public static string[] ReadLines(string file, int year)
    {
        return PuzzleInput.ReadFile(year, file).ReplaceLineEndings("\n").Split('\n');
    }

    public static JsonObject ReadJsonObject(string file, int year)
    {
        return JsonNode.Parse(PuzzleInput.ReadFile(year, file))!.AsObject();
    }

    public static JObject ReadJObject(string file, int year)
    {
        return JObject.Parse(PuzzleInput.ReadFile(year, file));
    }

    public static JToken ReadJToken(string file, int year)
    {
        return JToken.Parse(PuzzleInput.ReadFile(year, file));
    }
}
