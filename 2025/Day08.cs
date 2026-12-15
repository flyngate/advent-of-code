namespace AdventOfCode.Day08;

class DisjoinedSetUnion
{
    readonly Dictionary<int, int> Parent = [];

    public bool UnionSets(int a, int b)
    {
        a = FindSet(a);
        b = FindSet(b);

        if (a != b)
            Parent[b] = a;

        return a != b;
    }

    public int FindSet(int x)
    {
        if (!Parent.ContainsKey(x))
            return x;

        return FindSet(Parent[x]);
    }
}

public record struct Vec3(int X, int Y, int Z)
{
    public static double GetDistance(Vec3 a, Vec3 b)
    {
        return (
            Math.Pow(a.X - b.X, 2) +
            Math.Pow(a.Y - b.Y, 2) +
            Math.Pow(a.Z - b.Z, 2)
        );
    }
}

public class Solution
{
    readonly int NumberOfLargestCircuitsToMultiply = 3;

    static IEnumerable<(int I, int J, double Distance)> GetDistances(Vec3[] boxes)
    {
        for (int i = 0; i < boxes.Length; i++)
            for (int j = i + 1; j < boxes.Length; j++)
                yield return (i, j, Vec3.GetDistance(boxes[i], boxes[j]));
    }

    public long PartOne(string input, int numberOfPairsToConnect = 10)
    {
        var boxes = Parse(input);
        var dsu = new DisjoinedSetUnion();
        var distances = GetDistances(boxes)
            .OrderBy(item => item.Distance)
            .Take(numberOfPairsToConnect);
        Dictionary<int, int> hist = [];

        foreach (var (i, j, _) in distances)
            dsu.UnionSets(i, j);

        for (int i = 0; i < boxes.Length; i++)
        {
            var leader = dsu.FindSet(i);

            hist[leader] = hist.GetValueOrDefault(leader, 0) + 1;
        }

        return hist
            .Values
            .Order()
            .Reverse()
            .Take(NumberOfLargestCircuitsToMultiply)
            .Aggregate((a, b) => a * b);
    }

    public long PartTwo(string input)
    {
        var boxes = Parse(input);
        var dsu = new DisjoinedSetUnion();
        var distances = GetDistances(boxes)
            .OrderBy(item => item.Distance);
        var unions = 0;

        foreach (var (i, j, _) in distances)
        {
            if (dsu.UnionSets(i, j))
                unions++;

            if (unions == boxes.Length - 1)
                return (long) boxes[i].X * boxes[j].X;
        }

        return 0;
    }

    Vec3[] Parse(string input)
    {
        return [..input.Split("\n").Select(line =>
        {
            var nums = line.Split(",").Select(int.Parse).ToArray();

            return new Vec3(nums[0], nums[1], nums[2]);
        })];
    }
}
