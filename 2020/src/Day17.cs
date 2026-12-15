namespace AdventOfCode.Day17;

public class Solution
{
    public object PartOne(string input)
    {
        var lines = input.Split("\n");
        var map = (
            from i in Enumerable.Range(0, lines.Length)
            from j in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Vec3, bool>((i, j, 0), lines[i][j] == '#')
        ).ToDictionary();

        for (int i = 0; i < 6; i++)
        {
            Dictionary<Vec3, bool> next = [];
            Dictionary<Vec3, bool> adjDict = [];

            foreach (var pos in map.Keys)
            {
                foreach (var adj in GetAdjacent3(pos))
                    if (!map.ContainsKey(adj))
                        adjDict.TryAdd(adj, false);
            }

            foreach (var (pos, active) in map.Concat(adjDict))
            {
                var count = CountActive3(map, pos);

                if (active)
                {
                    next.Add(pos, count == 2 || count == 3);
                }
                else
                {
                    next.Add(pos, count == 3);
                }
            }

            map = next;
        }

        return map.Values.Count(x => x);
    }

    public object PartTwo(string input)
    {
        var lines = input.Split("\n");
        var map = (
            from i in Enumerable.Range(0, lines.Length)
            from j in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Vec4, bool>((i, j, 0, 0), lines[i][j] == '#')
        ).ToDictionary();

        for (int i = 0; i < 6; i++)
        {
            Dictionary<Vec4, bool> next = [];
            Dictionary<Vec4, bool> adjDict = [];

            foreach (var pos in map.Keys)
            {
                foreach (var adj in GetAdjacent4(pos))
                    if (!map.ContainsKey(adj))
                        adjDict.TryAdd(adj, false);
            }

            foreach (var (pos, active) in map.Concat(adjDict))
            {
                var count = CountActive4(map, pos);

                if (active)
                {
                    next.Add(pos, count == 2 || count == 3);
                }
                else
                {
                    next.Add(pos, count == 3);
                }
            }

            map = next;
        }

        return map.Values.Count(x => x);

    }

    int CountActive3(Dictionary<Vec3, bool> map, Vec3 pos) =>
        GetAdjacent3(pos).Count(v => map.ContainsKey(v) && map[v]);

    int CountActive4(Dictionary<Vec4, bool> map, Vec4 pos) =>
        GetAdjacent4(pos).Count(v => map.ContainsKey(v) && map[v]);

    IEnumerable<Vec3> GetAdjacent3(Vec3 v)
    {
        int[] diff = [-1, 0, 1];

        foreach (var x in diff)
            foreach (var y in diff)
                foreach (var z in diff)
                    if ((x, y, z) != (0, 0, 0))
                        yield return v + (x, y, z);
    }

    IEnumerable<Vec4> GetAdjacent4(Vec4 v)
    {
        int[] diff = [-1, 0, 1];

        foreach (var x in diff)
            foreach (var y in diff)
                foreach (var z in diff)
                    foreach (var w in diff)
                        if ((x, y, z, w) != (0, 0, 0, 0))
                            yield return v + new Vec4(x, y, z, w);
    }
}
