using System.Numerics;

namespace AdventOfCode.Day04;

public class Solution
{
    readonly Complex[] Adjacent = [
        new Complex(1, 0),
        new Complex(-1, 0),
        new Complex(0, 1),
        new Complex(0, -1),
        new Complex(1, -1),
        new Complex(-1, 1),
        new Complex(1, 1),
        new Complex(-1, -1),
    ];

    int CountAdjacent(Dictionary<Complex, int> grid, Complex xy)
    {
        return (
            from adj in Adjacent
            where grid.GetValueOrDefault(xy + adj, 0) == 1
            select 1
        ).Count();
    }

    public long PartOne(string input)
    {
        var grid = Parse(input);
        var result = 0;

        foreach (var xy in grid.Keys)
            if (grid[xy] == 1 && CountAdjacent(grid, xy) < 4)
                result += 1;

        return result;
    }

    public long PartTwo(string input)
    {
        var grid = Parse(input);
        var result = 0;
        List<Complex> removed = [];

        do
        {
            removed.Clear();

            foreach (var xy in grid.Keys)
                if (grid[xy] == 1 && CountAdjacent(grid, xy) < 4)
                    removed.Add(xy);

            foreach (var xy in removed)
                grid.Remove(xy);

            result += removed.Count;
        } while (removed.Count > 0);

        return result;
    }

    Dictionary<Complex, int> Parse(string input)
    {
        var lines = input.Split("\n");

        return (
            from x in Enumerable.Range(0, lines.Length)
            from y in Enumerable.Range(0, lines[0].Length)
            where lines[x][y] == '@'
            select new KeyValuePair<Complex, int>(new Complex(x, y), 1)
        ).ToDictionary();
    }
}