using System.Numerics;

namespace Day23;

class Parser
{
    public HashSet<Vector2> Parse(string[] lines)
    {
        var map = (from i in Enumerable.Range(0, lines.Length)
                   from j in Enumerable.Range(0, lines[0].Length)
                   where lines[i][j] == '#'
                   select new Vector2(i, j)
        ).ToHashSet();

        return map;
    }
}

class Solution
{
    static Vector2 NW = new Vector2(-1, -1);
    static Vector2 N = new Vector2(-1, 0);
    static Vector2 NE = new Vector2(-1, 1);
    static Vector2 SW = new Vector2(1, -1);
    static Vector2 S = new Vector2(1, 0);
    static Vector2 SE = new Vector2(1, 1);
    static Vector2 W = new Vector2(0, -1);
    static Vector2 E = new Vector2(0, 1);
    static Vector2[] Directions = [NW, N, NE, SW, S, SE, W, E];

    public (HashSet<Vector2>, int) Solve(HashSet<Vector2> map, int maxIterations)
    {
        List<Vector2[]> directionSets = [
            [N, NW, NE],
            [S, SW, SE],
            [W, NW, SW],
            [E, NE, SE]
        ];
        int iteration;

        for (iteration = 1; iteration <= maxIterations; iteration++)
        {
            Dictionary<Vector2, List<Vector2>> proposals = [];
            var next = new HashSet<Vector2>(map);
            var stop = true;

            // the first half of a round
            foreach (var elf in map)
            {
                var hasAdjElfs = Directions.Any(d => map.Contains(elf + d));

                if (!hasAdjElfs)
                    continue;

                foreach (var directionSet in directionSets)
                {
                    var hasElfs = directionSet.Any(d => map.Contains(elf + d));

                    if (hasElfs)
                        continue;

                    var dest = elf + directionSet[0];

                    if (!proposals.ContainsKey(dest))
                        proposals[dest] = [];

                    proposals[dest].Add(elf);

                    break;
                }
            }

            // the second half of a round
            foreach (var (dest, elfs) in proposals)
            {
                if (elfs.Count != 1)
                    continue;

                next.Remove(elfs[0]);
                next.Add(dest);

                stop = false;
            }

            // cycle direction sets
            directionSets.Add(directionSets[0]);
            directionSets.RemoveAt(0);

            // update map
            map = next;

            if (stop)
                break;
        }

        return (map, iteration);
    }
}

public class PartOne
{
    public long Solve(HashSet<Vector2> map)
    {
        var (newMap, _) = new Solution().Solve(map, 10);

        var minX = newMap.Select(v => v.X).Min();
        var maxX = newMap.Select(v => v.X).Max();
        var minY = newMap.Select(v => v.Y).Min();
        var maxY = newMap.Select(v => v.Y).Max();

        return (long)((maxX - minX + 1) * (maxY - minY + 1) - newMap.Count);
    }
}

public class PartTwo
{
    public long Solve(HashSet<Vector2> map)
    {
        var (_, iteration) = new Solution().Solve(map, int.MaxValue);

        return iteration;
    }
}