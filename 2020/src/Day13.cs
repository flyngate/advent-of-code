namespace AdventOfCode.Day13;

public class Solution
{
    public object PartOne(string input)
    {
        var (start, ids) = Parse(input);
        var minWait = int.MaxValue;
        var minId = 0;

        foreach (var id in ids)
        {
            if (id == -1)
                continue;

            var wait = start / id * id + id - start;

            if (wait < minWait)
            {
                minWait = wait;
                minId = id;
            }
        }

        return minWait * minId;
    }

    public object PartTwo(string input)
    {
        var (_, ids) = Parse(input);
        long period = ids[0];
        long acc = ids[0];
        long diff = 0;

        foreach (var id in ids.Skip(1))
        {
            diff++;

            if (id == -1)
                continue;

            for (long t = acc; ; t += period)
            {
                if ((t + diff) % id == 0)
                {
                    acc = t + diff;
                    period *= id;
                    diff = 0;
                    break;
                }
            }
        }

        return acc - ids.Length + 1;
    }

    (int, int[]) Parse(string input) {
        var lines = input.Split("\n");

        return (
            int.Parse(lines[0]),
            lines[1].Split(",").Select(x => x == "x" ? -1 : int.Parse(x)).ToArray()
        );
    }
}
