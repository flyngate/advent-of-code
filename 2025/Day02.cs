namespace AdventOfCode.Day02;

public class Solution
{
    static string Repeat(string s, int n) =>
        string.Concat(Enumerable.Repeat(s, n));

    static bool IsInvalid(long x, int maxRepeat)
    {
        var s = x.ToString();
        var l = s.Length;

        for (int k = l / 2; k >= 1; k--)
            if (l / k <= maxRepeat && l % k == 0 && Repeat(s[0..k], l / k) == s)
                return true;

        return false;
    }

    long Solve(string input, int maxRepeat)
    {
        var ranges = Parse(input);
        var result = 0L;

        foreach (var range in ranges)
        {
            for (long x = range[0]; x <= range[1]; x++)
            {
                if (IsInvalid(x, maxRepeat))
                {
                    result += x;
                }
            }
        }
        
        return result;
    }

    public long PartOne(string input) =>
        Solve(input, 2);

    public long PartTwo(string input) =>
        Solve(input, 1000);

    long[][] Parse(string input)
    {
        return [..input
            .Split(",")
            .Select(range => range.Split("-").Select(long.Parse).ToArray())
        ];
    }
}