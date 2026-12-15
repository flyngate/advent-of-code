namespace AdventOfCode.Day12;

public class Solution
{
    public long PartOne(string input)
    {
        var blocks = input.Split("\n\n");
        var shapes = blocks
            .SkipLast(1)
            .Select(block => block.Count(c => c == '#'))
            .ToArray();
        var result = 0;
        var regions = blocks.Last().Split("\n").ToArray();

        foreach (var region in regions)
        {
            var parts = region.Split(": ");
            var sizes = parts[0].Split("x").Select(int.Parse).ToArray();
            var counts = parts[1].Split(" ").Select(int.Parse).ToArray();
            var area = sizes[0] * sizes[1];
            var shapeArea = counts.Zip(shapes).Aggregate(0, (acc, x) => acc + x.First * x.Second);

            if (area >= shapeArea)
                result += 1;
        }

        return result;
    }

    public long PartTwo(string input)
    {
        return 0;
    }
}
