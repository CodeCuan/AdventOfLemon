using AdventOfLemon.Constants;
using AdventOfLemon.Data;
using AdventOfLemon.Framework;
using AdventOfLemon.Utilities;
using AdventOfLemon.Utilities.DataStructures;

namespace AdventOfLemon.Advent2025;

[Puzzle(2025, 9, "Red Carpet")]
public class Day09RedCarpet : Puzzle
{
    public override object? PartOne() => GetLargestRectangle(AdventData2025.Day9RedCarpets);

    public override object? PartTwo() =>
        GetLargestFullRectangle(AdventData2025.Day9RedCarpets, false);

    public long GetLargestRectangle(string input)
    {
        var rectangles = GetRectangles(input);
        var biggestRectangle =
            rectangles.MaxBy(rectangle => rectangle.Area)
            ?? throw new Exception("There are no rectangles");
        return biggestRectangle.Area;
    }

    public long GetLargestFullRectangle(string input, bool paint = true)
    {
        var rectangles = GetRectangles(input).OrderByDescending(rect => rect.Area).ToList();
        var borderRectangles = rectangles.Where(rect => rect.Is2DLine).ToList();
        var shapeChains = GetChains(borderRectangles);
        shapeChains = BreakChains(shapeChains).ToList();
        List<long> rectangleAreas = [];
        foreach (var chain in shapeChains)
        {
            var validRectangles = rectangles
                .Where(rect =>
                    chain.coordinates.Contains(rect.Corner1)
                    && chain.coordinates.Contains(rect.Corner2)
                )
                .ToList();
            Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap = new();
            foreach (var rectangle in validRectangles)
                rectangle.PaintCoordinates(coordinateMap);
            if (Log.IsDebugEnabled)
                Log.Debug($"Logging chain {chain}");
            Paint(coordinateMap, paint);
            var bigRectangle = FindBiggestFullRectangle(validRectangles, coordinateMap);
            rectangleAreas.Add(bigRectangle.Area);
        }
        return rectangleAreas.Max();
    }

    public List<RectangleChain> GetChains(List<Rectangle2D> rectangles)
    {
        List<RectangleChain> chains = [];
        foreach (var rectangle in rectangles)
        {
            AddToChain(rectangle, chains);
        }
        foreach (var chain in chains.ToList())
        {
            foreach (var matchChain in chains.Where(ch => ch != chain))
            {
                if (matchChain.coordinates.Overlaps(chain.coordinates))
                {
                    matchChain.Rectangles.AddRange(chain.Rectangles);
                    matchChain.coordinates.UnionWith(chain.coordinates);
                    chains.Remove(chain);
                    break;
                }
            }
        }

        return chains;
    }

    public IEnumerable<RectangleChain> BreakChains(List<RectangleChain> chains)
    {
        foreach (var chain in chains)
        {
            foreach (var loop in BreakChain(chain))
            {
                yield return loop;
            }
        }
    }

    public IEnumerable<RectangleChain> BreakChain(RectangleChain parentChain)
    {
        var startingEdge = parentChain.Rectangles.First();
        foreach (
            var chain in ChaseChains(
                parentChain,
                startingEdge.Corner1,
                new OrderedDictionary<Coordinate2D, Rectangle2D>()
                {
                    { startingEdge.Corner2, startingEdge },
                },
                [startingEdge.Corner1, startingEdge.Corner2]
            )
        )
        {
            yield return chain;
        }
    }

    public IEnumerable<RectangleChain> ChaseChains(
        RectangleChain chain,
        Coordinate2D currentPoint,
        OrderedDictionary<Coordinate2D, Rectangle2D> path,
        HashSet<Coordinate2D> processedPoints
    )
    {
        var nextEdges = chain
            .Rectangles.Where(rect =>
                rect != path.Values.Last()
                && (rect.Corner1.Equals(currentPoint) || rect.Corner2.Equals(currentPoint))
            )
            .ToList();
        if (nextEdges.Count == 0)
            yield break;
        foreach (var edge in GetLeftFirst(path.Values.Last(), currentPoint, nextEdges))
        {
            var nextPoint = edge.GetOtherCorner(currentPoint);
            if (processedPoints.Contains(nextPoint))
            {
                if (path.Count == 0)
                    continue;
                var matchPoint = nextPoint;
                if (!path.ContainsKey(matchPoint))
                {
                    matchPoint = path.FirstOrDefault(pair =>
                        pair.Value.IsLineAndContainsPoint(nextPoint)
                    ).Key;
                    if (matchPoint == default)
                        continue;
                }
                var shapeStart = path.IndexOf(matchPoint);
                var newChainSetItems = path.Skip(shapeStart).ToList();
                var newChainSet = newChainSetItems.Select(x => x.Value).ToList();
                newChainSet.Add(edge);
                chain.Rectangles.RemoveAll(newChainSet.Contains);
                foreach (var completedSection in newChainSetItems)
                {
                    path.Remove(completedSection.Key);
                }
                yield return new RectangleChain(newChainSet);
            }
            else
            {
                edge.AddCoordinatesToList(processedPoints);
                path.Add(nextPoint, edge);

                foreach (var newChain in ChaseChains(chain, nextPoint, path, processedPoints))
                {
                    yield return newChain;
                }
            }
        }
    }

    public IEnumerable<Rectangle2D> GetLeftFirst(
        Rectangle2D currentEdge,
        Coordinate2D leadingPoint,
        List<Rectangle2D> paths
    )
    {
        foreach (
            var direction in CardinalDirectionConstants.LeftOrdering[
                currentEdge.GetDirectionOfRectangle(leadingPoint)
            ]
        )
        {
            foreach (
                var edge in paths
                    .Where(path =>
                        direction
                        == CardinalDirectionConstants.InvertDirection[
                            path.GetDirectionOfRectangle(leadingPoint)
                        ]
                    )
                    .OrderBy(x => x.Area)
            )
            {
                yield return edge;
            }
        }
    }

    private void AddToChain(Rectangle2D rectangle, List<RectangleChain> chains)
    {
        foreach (var chain in chains)
        {
            if (
                chain.coordinates.Contains(rectangle.Corner1)
                || chain.coordinates.Contains(rectangle.Corner2)
            )
            {
                chain.Rectangles.Add(rectangle);
                chain.coordinates.Add(rectangle.Corner1);
                chain.coordinates.Add(rectangle.Corner2);
                return;
            }
        }
        var newChain = new RectangleChain();
        newChain.Rectangles.Add(rectangle);
        newChain.coordinates.Add(rectangle.Corner1);
        newChain.coordinates.Add(rectangle.Corner2);
        chains.Add(newChain);
    }

    private Rectangle2D FindBiggestFullRectangle(
        List<Rectangle2D> rectangles,
        Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap
    )
    {
        foreach (var rectangle in rectangles)
        {
            if (rectangle.IsValidRectangle(coordinateMap))
            {
                return rectangle;
            }
        }
        throw new Exception("No valid rectangle found");
    }

    private List<Rectangle2D> GetRectangles(string input)
    {
        var redCarpets = DataParser
            .SplitLines(input)
            .Select(inputLine => Coordinate2D.Parse(inputLine))
            .ToList();
        List<Coordinate2D> unusedCarpets = [.. redCarpets];
        List<Rectangle2D> rectangles = [];
        foreach (var redCarpet in redCarpets)
        {
            unusedCarpets.Remove(redCarpet);
            rectangles.AddRange(
                unusedCarpets.Select(unusedCarpets => new Rectangle2D(redCarpet, unusedCarpets))
            );
        }
        return rectangles;
    }

    public void Paint(Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap, bool paint)
    {
        if (!paint)
            return;
        for (
            long y = coordinateMap.Values.Min(y => y.Position.Y);
            y <= coordinateMap.Values.Max(y => y.Position.Y);
            y++
        )
        {
            string line = "";
            for (
                long x = coordinateMap.Values.Min(x => x.Position.X);
                x <= coordinateMap.Values.Max(x => x.Position.X);
                x++
            )
            {
                var coordinateKey = new Coordinate2D(x, y);
                if (
                    !coordinateMap.TryGetValue(coordinateKey, out var coordinate)
                    || coordinate.IsNone
                )
                {
                    line += ".";
                    continue;
                }
                if (coordinate.IsRed)
                {
                    line += "#";
                }
                else if (coordinate.IsGreen)
                {
                    line += "X";
                }
            }
            Log.Debug(line);
        }
    }

    public class Rectangle2D
    {
        public Coordinate2D Corner1;
        public Coordinate2D Corner2;
        public long Area;

        public CardinalDirection GetDirectionOfRectangle(Coordinate2D leadingPoint)
        {
            if (IsHorizontal)
            {
                if (leadingPoint.X == Math.Max(Corner1.X, Corner2.X))
                    return CardinalDirection.Right;
                else
                    return CardinalDirection.Left;
            }
            if (IsVertical)
            {
                if (leadingPoint.Y == Math.Max(Corner1.Y, Corner2.Y))
                    return CardinalDirection.Down;
                else
                    return CardinalDirection.Up;
            }
            throw new Exception("Not cardinal rectangle");
        }

        public void AddCoordinatesToList(ICollection<Coordinate2D> collection)
        {
            collection.Add(Corner1);
            collection.Add(Corner2);
        }

        public override string ToString()
        {
            return $"{Corner1}|{Corner2}";
        }

        public bool Is2DLine
        {
            get { return Corner1.X == Corner2.X || Corner1.Y == Corner2.Y; }
        }

        public bool IsHorizontal
        {
            get { return Corner1.Y == Corner2.Y; }
        }

        public bool IsVertical
        {
            get { return Corner1.X == Corner2.X; }
        }

        public Rectangle2D(Coordinate2D corner1, Coordinate2D corner2)
        {
            Corner1 = corner1;
            Corner2 = corner2;
            Area = corner1.GetInclusiveArea(corner2);
        }

        public Coordinate2D GetOtherCorner(Coordinate2D corner)
        {
            if (corner == Corner1)
                return Corner2;
            if (corner == Corner2)
                return Corner1;
            throw new Exception("Corner not part of rectangle");
        }

        public void PaintCoordinates(Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap)
        {
            foreach (var coordinateKey in GetPartialBorder())
            {
                if (!coordinateMap.TryGetValue(coordinateKey, out var coordinate))
                {
                    coordinate = new CarpetCoordinate2D(coordinateKey);
                    coordinateMap[coordinateKey] = coordinate;
                }
                if (!coordinate.IsRed)
                    if (coordinate.Position == Corner1 || coordinate.Position == Corner2)
                        coordinate.IsRed = true;
                    else
                    {
                        coordinate.IsGreen = true;
                    }
            }
        }

        public bool IsValidRectangle(Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap)
        {
            if (Is2DLine)
                return true;
            var point1Direction = GetCornerDirectionPoint1();
            switch (point1Direction)
            {
                case CornerDirection.DownLeft:
                    var tmpCornerDL = Corner2;
                    Corner2 = Corner1;
                    Corner1 = tmpCornerDL;
                    point1Direction = CornerDirection.UpRight;
                    break;
                case CornerDirection.DownRight:
                    var tmpCornerDR = Corner2;
                    Corner2 = Corner1;
                    Corner1 = tmpCornerDR;
                    point1Direction = CornerDirection.UpLeft;
                    break;
            }
            switch (point1Direction)
            {
                case CornerDirection.UpLeft:
                    return IsValidInDirection(
                            coordinateMap,
                            Corner2.X,
                            Corner1.Y,
                            CardinalDirection.Right
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner1.X,
                            Corner2.Y,
                            CardinalDirection.Down
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner1.X,
                            Corner2.Y,
                            CardinalDirection.Left
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner2.X,
                            Corner1.Y,
                            CardinalDirection.Up
                        );
                case CornerDirection.UpRight:
                    return IsValidInDirection(
                            coordinateMap,
                            Corner1.X,
                            Corner2.Y,
                            CardinalDirection.Right
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner1.X,
                            Corner2.Y,
                            CardinalDirection.Down
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner2.X,
                            Corner1.Y,
                            CardinalDirection.Left
                        )
                        && IsValidInDirection(
                            coordinateMap,
                            Corner2.X,
                            Corner1.Y,
                            CardinalDirection.Up
                        );
                default:
                    throw new Exception("I messed up");
            }
        }

        private bool IsValidInDirection(
            Dictionary<Coordinate2D, CarpetCoordinate2D> coordinateMap,
            long x,
            long y,
            CardinalDirection cardinalDirection
        )
        {
            switch (cardinalDirection)
            {
                case CardinalDirection.Up:
                    return coordinateMap.Keys.Any(coord => coord.X == x && coord.Y <= y);
                case CardinalDirection.Down:
                    return coordinateMap.Keys.Any(coord => coord.X == x && coord.Y >= y);
                case CardinalDirection.Left:
                    return coordinateMap.Keys.Any(coord => coord.X <= x && coord.Y == y);

                case CardinalDirection.Right:
                    return coordinateMap.Keys.Any(coord => coord.X >= x && coord.Y == y);
                default:
                    throw new Exception($"I messed up - {cardinalDirection}");
            }
        }

        private CornerDirection GetCornerDirectionPoint1()
        {
            if (Corner1.X < Corner2.X)
                if (Corner1.Y < Corner2.Y)
                    return CornerDirection.UpLeft;
                else
                    return CornerDirection.DownLeft;
            else if (Corner1.Y < Corner2.Y)
                return CornerDirection.UpRight;
            else
                return CornerDirection.DownRight;
        }

        private IEnumerable<Coordinate2D> GetPartialBorder()
        {
            if (Is2DLine)
                for (
                    long x = Math.Min(Corner1.X, Corner2.X);
                    x <= Math.Max(Corner1.X, Corner2.X);
                    x++
                )
                {
                    for (
                        long y = Math.Min(Corner1.Y, Corner2.Y);
                        y <= Math.Max(Corner1.Y, Corner2.Y);
                        y++
                    )
                    {
                        yield return new Coordinate2D(x, y);
                    }
                }
            yield return Corner1;
            yield return Corner2;
        }

        public bool ContainsMainCorner(Coordinate2D key)
        {
            return Corner1 == key || Corner2 == key;
        }

        public bool IsLineAndContainsPoint(Coordinate2D point)
        {
            return IsHorizontal && point.Y == Corner1.Y || IsVertical && point.X == Corner1.X;
        }
    }

    public class CarpetCoordinate2D(Coordinate2D position)
    {
        public Coordinate2D Position { get; } = position;
        public bool IsRed = false;
        public bool IsGreen = false;
        public bool IsNone
        {
            get { return !IsRed && !IsGreen; }
        }
    }

    public class RectangleChain
    {
        public HashSet<Coordinate2D> coordinates = [];
        public List<Rectangle2D> Rectangles = [];

        public RectangleChain() { }

        public RectangleChain(List<Rectangle2D> newChainSet)
        {
            Rectangles = newChainSet;
            foreach (var rectangle in newChainSet)
            {
                rectangle.AddCoordinatesToList(coordinates);
            }
        }

        public override string ToString()
        {
            return string.Join('|', Rectangles);
        }
    }
}
