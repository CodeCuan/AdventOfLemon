namespace AdventOfLemon.Utilities.DataStructures;

public class Grid2D
{
    public Coordinate2D Size { get; set; }
    public IReadOnlyDictionary<Coordinate2D, char> Points => _points;
    private SortedDictionary<Coordinate2D, char> _points = [];

    public Grid2D(string sourceData, char matchChar)
    {
        var dataLines = DataParser.SplitLines(sourceData);
        Size = new Coordinate2D(dataLines[0].Length, dataLines.Count);
        foreach (var y in Enumerable.Range(0, (int)Size.Y))
        {
            var line = dataLines[y];
            foreach (var x in Enumerable.Range(0, (int)Size.X))
            {
                if (line[x] == matchChar)
                {
                    _points[new Coordinate2D(x, y)] = matchChar;
                }
            }
        }
    }
}
