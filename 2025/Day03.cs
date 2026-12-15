namespace AdventOfCode.Day03;

public class Solution
{
    long Solve(string input, int n)
    {
        var banks = Parse(input);
        var result = 0L;

        foreach (var bank in banks)
        {
            var startIndex = 0;
            var joltage = 0L;

            for (var k = n - 1; k >= 0; k--)
            {
                var max = 0L;

                for (int i = startIndex; i < bank.Length - k; i++)
                {
                    if (bank[i] > max)
                    {
                        max = bank[i];
                        startIndex = i + 1;
                    }
                }

                joltage = joltage * 10 + max;
            }

            result += joltage;
        }

        return result;

    }

    public long PartOne(string input) =>
        Solve(input, 2);

    public long PartTwo(string input) =>
        Solve(input, 12);

    long[][] Parse(string input)
    {
        return [..input
            .Split("\n")
            .Select(bank => bank.ToArray().Select(c => (long) c - '0').ToArray())
        ];
    }
}