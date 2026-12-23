using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;

namespace AdventOfLemon.Advent2015;

[Puzzle(2015, 15, "Ingredients")]
public class Day15Ingredients : Puzzle
{
    public override object? PartOne() => GetTotalScore(AdventData2015.Day15IngredientData);

    public override object? PartTwo() =>
        GetTotalScore(AdventData2015.Day15IngredientData, caloryReq: 500);

    public long GetTotalScore(string input, int maxSpoonfuls = 100, int? caloryReq = null)
    {
        var ingredients = DataParser.SplitLines(input).Select(i => new Ingredient(i)).ToList();
        var scores = GetScores(ingredients, ingredientSpace: maxSpoonfuls, caloryReq: caloryReq);
        return scores.Max();
    }

    public IEnumerable<long> GetScores(
        List<Ingredient> ingredients,
        int activeIndex = 0,
        int ingredientSpace = 100,
        int? caloryReq = null
    )
    {
        var activeIngredient = ingredients[activeIndex];
        activeIndex++;
        if (activeIndex == ingredients.Count)
        {
            activeIngredient.Spoonfuls = ingredientSpace;
            yield return CalculateIngredients(ingredients, caloryReq);
            yield break;
        }

        for (int i = 0; i <= ingredientSpace; i++)
        {
            activeIngredient.Spoonfuls = i;
            foreach (
                var score in GetScores(
                    ingredients,
                    activeIndex,
                    ingredientSpace - i,
                    caloryReq: caloryReq
                )
            )
            {
                yield return score;
            }
        }
    }

    private static long CalculateIngredients(List<Ingredient> ingredients, int? caloryReq)
    {
        if (caloryReq.HasValue && ingredients.Sum(i => i.Calories * i.Spoonfuls) != caloryReq.Value)
            return 0;
        List<long> scores =
        [
            ingredients.Sum(i => i.Capacity * i.Spoonfuls),
            ingredients.Sum(i => i.Durability * i.Spoonfuls),
            ingredients.Sum(i => i.Flavor * i.Spoonfuls),
            ingredients.Sum(i => i.Texture * i.Spoonfuls),
        ];
        if (scores.Any(s => s <= 0))
            return 0;
        var totalScore = scores.Aggregate(1L, (currentProduct, value) => currentProduct * value);
        return totalScore;
    }

    public class Ingredient
    {
        public Ingredient(string input)
        {
            var inputParts = input.Split([' ', ':', ','], StringSplitOptions.RemoveEmptyEntries);
            Name = inputParts[0];
            Capacity = int.Parse(inputParts[2]);
            Durability = int.Parse(inputParts[4]);
            Flavor = int.Parse(inputParts[6]);
            Texture = int.Parse(inputParts[8]);
            Calories = int.Parse(inputParts[10]);
        }

        public string Name { get; set; }
        public long Capacity { get; set; }
        public long Durability { get; set; }
        public long Flavor { get; set; }
        public long Texture { get; set; }
        public long Calories { get; set; }

        public int Spoonfuls = 0;

        public override string ToString()
        {
            return $"{Spoonfuls}*{Name}";
        }
    }
}
