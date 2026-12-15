using System.Text.RegularExpressions;

namespace AdventOfCode.Day06;

public class Solution
{
    public object PartOne(string input)
    {
        var (numbers, ops) = Parse1(input);
        var result = 0L;

        for (int i = 0; i < ops.Length; i++)
        {
            long x = numbers[0][i];

            for (int j = 1; j < numbers.Length; j++)
            {
                x = ops[i] == "*" ? x * numbers[j][i] : x + numbers[j][i];
            }

            result += x;
        }

        return result;
    }

    public object PartTwo(string input)
    {
        var lines = input.Split("\n");
        var ops = Regex.Split(lines.Last().Trim(), "\\s+");
        var opIndex = ops.Length - 1;
        var result = 0L;
        var x = 0L;

        lines = lines.SkipLast(1).ToArray();

        for (int j = lines[0].Length - 1; j >= 0; j--)
        {
            var acc = "";

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i][j] != ' ')
                {
                    acc += lines[i][j];
                }
            }

            long num = acc == "" ? 0 : long.Parse(acc);

            if (num == 0)
            {
                result += x;
                x = 0;
                opIndex--;
            } else if (x == 0)
            {
                x = num;
            } else
            {
                x = ops[opIndex] == "*" ? x * num : x + num;
            }
        }

        result += x;

        return result;
    }

    (int[][], string[]) Parse1(string input)
    {
        List<(char, int[])> result = [];

        var lines = input.Split("\n");
        var numbers = lines
            .SkipLast(1)
            .Select(line => Regex.Split(line.Trim(), "\\s+").Select(int.Parse).ToArray())
            .ToArray();
        var ops = Regex.Split(lines.Last(), "\\s+").ToArray();

        return (numbers, ops);
    }
}
