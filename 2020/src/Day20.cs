namespace AdventOfCode.Day20;

class Utils
{
    public static IEnumerable<string[]> GetOrientations(string[] image)
    {
        var current = image;

        for (int i = 0; i < 4; i++)
        {
            yield return current;
            yield return FlipVertically(current);

            current = Rotate(current);
        }
    }

    public static string[] Rotate(string[] image)
    {
        var values = from i in Enumerable.Range(0, image[0].Length)
                     select string.Join("", GetSlice(image, 0, i, 1, 0).Reverse());

        return [.. values];
    }

    public static string[] FlipVertically(string[] image)
    {
        var n = image.Length;
        var values = from i in Enumerable.Range(0, n)
                     select image[n - i - 1];

        return [.. values];
    }

    public static string GetSlice(string[] image, int x, int y, int dx, int dy)
    {
        var result = "";

        while (x >= 0 && y >= 0 && x < image.Length && y < image[0].Length)
        {
            result += image[x][y];
            x += dx;
            y += dy;
        }

        return result;
    }
}

record struct Tile(int Id, string[] Values)
{
    public readonly IEnumerable<Tile> GetVariants()
    {
        var id = Id;

        return Utils.GetOrientations(Values).Select(values => new Tile(id, values));
    }

    readonly string GetSlice(int x, int y, int dx, int dy) =>
        Utils.GetSlice(Values, x, y, dx, dy);

    public string[] GetEdges() =>
        [Top(), Bottom(), Left(), Right()];

    public string Top() =>
        Values.First();

    public string Bottom() =>
        Values.Last();

    public string Left() =>
        GetSlice(0, 0, 1, 0);

    public string Right() =>
        GetSlice(0, Values.Length - 1, 1, 0);
}

public class Solution
{
    readonly string[] Monster = [
        "                  # ",
        "#    ##    ##    ###",
        " #  #  #  #  #  #   "
    ];

    public object PartOne(string input)
    {
        var tiles = Parse(input);
        var puzzle = AssemblePuzzle(tiles);
        var n = puzzle.GetLength(0);
        var coordLst = new (int, int)[] {
            (0, 0),
            (0, n - 1),
            (n - 1, 0),
            (n - 1, n - 1)
        };

        return coordLst
            .Select(coord => (long)puzzle[coord.Item1, coord.Item2].Id)
            .Aggregate((a, b) => a * b);
    }

    public object PartTwo(string input)
    {
        var tiles = Parse(input);
        var puzzle = AssemblePuzzle(tiles);
        var image = GetImage(puzzle);
        var sharpAmount = CountSharp(image.Values);
        var monsterSharpAmount = CountMonsters(image);

        return sharpAmount - monsterSharpAmount;
    }

    Tile[,] AssemblePuzzle(Tile[] tiles)
    {
        Dictionary<string, HashSet<int>> edgeDict = [];

        foreach (var tile in tiles)
        {
            var edges = tile.GetEdges();

            foreach (var edge in edges)
            {
                if (!edgeDict.ContainsKey(edge))
                    edgeDict[edge] = [];

                edgeDict[edge].Add(tile.Id);
            }
        }

        foreach (var edge in edgeDict.Keys)
        {
            var rev = string.Join("", edge.Reverse());

            if (edgeDict.ContainsKey(rev))
            {
                edgeDict[edge].UnionWith(edgeDict[rev]);
                edgeDict.Remove(rev);
            }
        }

        var imageEdges = edgeDict
            .Where(kv => kv.Value.Count == 1)
            .Select(kv => kv.Key)
            .ToHashSet();
        var revImageEdges = imageEdges.Select(edge => string.Join("", edge.Reverse())).ToArray();

        imageEdges.UnionWith(revImageEdges);

        var cornerId = edgeDict.Where(kv => kv.Value.Count == 1)
            .GroupBy(kv => kv.Value.First())
            .Where(g => g.Count() == 2)
            .Select(g => g.Key)
            .First();
        var corner = tiles.First(tile => tile.Id == cornerId);
        var n = (int)Math.Sqrt(tiles.Length);
        var puzzle = new Tile[n, n];

        HashSet<int> seen = [];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                Tile? top = i > 0 ? puzzle[i - 1, j] : null;
                Tile? left = j > 0 ? puzzle[i, j - 1] : null;
                IEnumerable<Tile> variants = (i == 0 && j == 0)
                    ? corner.GetVariants()
                    : (from tile in tiles from variant in tile.GetVariants() select variant);

                foreach (var variant in variants)
                {
                    if (Fits(imageEdges, variant, top, left) && !seen.Contains(variant.Id))
                    {
                        puzzle[i, j] = variant;
                        seen.Add(variant.Id);

                        break;
                    }
                }

                if (puzzle[i, j].Id == 0)
                    throw new Exception("Can't assemble the puzzle.");
            }

        return puzzle;
    }

    bool Fits(HashSet<string> edges, Tile tile, Tile? top, Tile? left)
    {
        bool edgeFits(string? adjEdge, string tileEdge) =>
            adjEdge == null ? edges.Contains(tileEdge) : adjEdge == tileEdge;

        return edgeFits(left?.Right(), tile.Left()) && edgeFits(top?.Bottom(), tile.Top());
    }

    Tile GetImage(Tile[,] puzzle)
    {
        var tileSize = puzzle[0, 0].Values.Length;
        string[] lines = new string[puzzle.GetLength(0) * (tileSize - 2)];

        for (int i = 0; i < puzzle.GetLength(0); i++)
            for (int j = 0; j < puzzle.GetLength(1); j++)
            {
                var tile = puzzle[i, j];

                for (int k = 0; k < tileSize - 2; k++)
                    lines[i * (tileSize - 2) + k] += tile.Values[k + 1][1..^1];
            }

        return new Tile(0, lines);
    }

    int CountSharp(string[] image) =>
        image.Select(line => line.Count(c => c == '#')).Sum();

    int CountMonsters(Tile image)
    {
        foreach (var variant in image.GetVariants())
        {
            var amount = CountMonstersInImage(variant.Values, Monster);

            if (amount > 0)
                return amount;
        }

        return 0;
    }

    int CountMonstersInImage(string[] image, string[] monster)
    {
        HashSet<Vec2> imageToHashSet(string[] im)
        {
            var coords = (
                from i in Enumerable.Range(0, im.Length)
                from j in Enumerable.Range(0, im[0].Length)
                where im[i][j] == '#'
                select new Vec2(i, j)
            );

            return [.. coords];
        }

        var imageSet = imageToHashSet(image);
        var monsterSet = imageToHashSet(monster);

        return (
            from i in Enumerable.Range(0, image.Length)
            from j in Enumerable.Range(0, image[0].Length)
            let baseCoord = new Vec2(i, j)
            let monsterCoords = monsterSet.Select(coord => baseCoord + coord)
            where monsterCoords.All(imageSet.Contains)
            select monsterCoords
        ).SelectMany(x => x).ToHashSet().Count;
    }

    Tile[] Parse(string input)
    {
        var blocks = input.Split("\n\n");

        return blocks.Select(block =>
        {
            var lines = block.Split("\n");

            return new Tile(int.Parse(lines[0][5..^1]), lines[1..]);
        }).ToArray();
    }
}