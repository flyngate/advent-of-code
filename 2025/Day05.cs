using System.IO.Pipelines;

namespace AdventOfCode.Day05;

public class Solution
{
    bool IsFresh(long ingredient, long[][] ranges)
    {
        foreach (var range in ranges)
        {
            if (range[0] <= ingredient && ingredient <= range[1])
            {
                return true;
            }
        }

        return false;
    }

    public object PartOne(string input)
    {
        var (ranges, ingredients) = Parse(input);

        return ingredients
            .Where(ingredient => IsFresh(ingredient, ranges))
            .Count();
    }

    public object PartTwo(string input)
    {
        var (ranges, _) = Parse(input);
        var result = 0L;
        var lastEnd = 0L;

        foreach (var range in ranges)
        {
            var start = Math.Max(range[0], lastEnd);
            var len = Math.Max(0, range[1] - start + 1);

            result += len;
            lastEnd = Math.Max(start, range[1] + 1);
        }

        return result;
    }

    (long[][] Ranges, long[] Ingredients) Parse(string input)
    {
        var blocks = input.Split("\n\n");
        var ranges = blocks[0]
            .Split("\n")
            .Select(line => line.Split("-").Select(long.Parse).ToArray())
            .OrderBy(range => range[0])
            .ToArray();
        var ingredients = blocks[1]
            .Split("\n")
            .Select(long.Parse)
            .ToArray();

        return (ranges, ingredients);
    }
}
