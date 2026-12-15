namespace AdventOfCode.Day23;

public class Solution
{
    public object PartOne(string input)
    {
        var cups = input.ToArray().Select(c => c.ToString()).Select(int.Parse).ToArray();
        var nextCup = Solve(cups, 100);
        var result = "";
        var currentCup = nextCup[1];

        while (currentCup != 1) {
            result += currentCup;
            currentCup = nextCup[currentCup];
        }

        return result;
    }

    public object PartTwo(string input)
    {
        var cupsLst = input.ToArray().Select(c => c.ToString()).Select(int.Parse).ToList();
        var value = cupsLst.Max() + 1;

        for (int i = cupsLst.Count; i < 1_000_000; i++, value++)
            cupsLst.Add(value);

        var nextCup = Solve([..cupsLst], 10_000_000);
        long a = nextCup[1];
        long b = nextCup[a];

        return a * b;
    }

    int[] Solve(int[] cups, int movesAmount)
    {
        var minCup = cups.Min();
        var maxCup = cups.Max();
        var currentCup = cups[0];
        int[] nextCup = new int[maxCup + 1];

        for (int i = 0; i < cups.Length - 1; i++)
            nextCup[cups[i]] = cups[i + 1];

        nextCup[cups.Last()] = cups[0];

        for (int i = 0; i < movesAmount; i++)
        {
            var cup1 = nextCup[currentCup];
            var cup2 = nextCup[cup1];
            var cup3 = nextCup[cup2];
            var dest = currentCup - 1;

            if (dest < minCup)
                dest = maxCup;

            while (dest == cup1 || dest == cup2 || dest == cup3 || nextCup[dest] == 0)
            {
                dest -= 1;

                if (dest < minCup)
                    dest = maxCup;
            }

            var nextDest = nextCup[dest];

            nextCup[currentCup] = nextCup[cup3];
            nextCup[dest] = cup1;
            nextCup[cup3] = nextDest;
            currentCup = nextCup[currentCup];
        }

        return nextCup;
    }
}
