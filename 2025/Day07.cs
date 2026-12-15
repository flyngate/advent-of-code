namespace AdventOfCode.Day07;

public class Solution
{
    public object PartOne(string input)
    {
        var lines = input.Split("\n").Select(line => line.ToArray()).ToArray();
        var splits = 0;

        for (int i = 1; i < lines.Length; i++)
        {
            for (int j = 0; j < lines[0].Length; j++)
            {
                if (new char[] { 'S', '|' }.Contains(lines[i - 1][j]))
                {
                    if (lines[i][j] == '^')
                    {
                        splits++;
                        lines[i][j - 1] = lines[i][j + 1] = '|';
                    } else
                    {
                        lines[i][j] = '|';
                    }
                }
            }
        }

        return splits;
    }

    public object PartTwo(string input)
    {
        var lines = input.Split("\n").Select(line => line.ToArray()).ToArray();
        var dp = new long[lines.Length, lines[0].Length];
        
        dp[0, lines[0].IndexOf('S')] = 1;

        for (int i = 1; i < lines.Length; i++)
        {
            for (int j = 0; j < lines[0].Length; j++)
            {
                if (dp[i - 1, j] > 0)
                {
                    if (lines[i][j] == '^')
                    {
                        dp[i, j - 1] += dp[i - 1, j];
                        dp[i, j + 1] += dp[i - 1, j];
                    } else
                    {
                        dp[i, j] += dp[i - 1, j];
                    }
                }
            }
        }

        return Enumerable.Range(0, dp.GetLength(1))
            .Select(i => (long) dp[dp.GetLength(0) - 1, i])
            .Sum();
    }
}
