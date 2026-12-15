namespace AdventOfCode.Day11;

public class Solution
{
    int Dfs1(Dictionary<string, string[]> graph, string src, string dst)
    {
        if (src == dst)
            return 1;

        if (graph.TryGetValue(src, out string[]? value))
            return value.Sum(x => Dfs1(graph, x, dst));

        return 0;
    }

    public long PartOne(string input)
    {
        var graph = Parse(input);

        return Dfs1(graph, "you", "out");
    }

    int GlobalCounter = 0;

    Dictionary<(string, bool, bool), long> Cache = [];


    long Dfs2(Dictionary<string, string[]> graph, string src, string dst, bool fft, bool dac)
    {
        var key = (src, fft, dac);

        if (Cache.TryGetValue(key, out long value1))
            return value1;

        if (src == dst && fft && dac)
        {
            GlobalCounter += 1;

            return 1;
        }
        
        if (src == "fft")
            fft = true;
        
        if (src == "dac")
            dac = true;
        
        if (graph.TryGetValue(src, out string[]? value2))
        {
            return value2.Sum(x =>
            {
                var result = Dfs2(graph, x, dst, fft, dac);

                Cache[(x, fft, dac)] = result;

                return result;
            });
        }

        return 0;
    }

    public long PartTwo(string input)
    {
        var graph = Parse(input);

        return Dfs2(graph, "svr", "out", false, false);
    }

    Dictionary<string, string[]> Parse(string input)
    {
        return (
            from line in input.Split("\n")
            let parts = line.Split(": ")
            let src = parts[0]
            let dst = parts[1].Split(" ").ToArray()
            select new KeyValuePair<string, string[]>(src, dst)
        ).ToDictionary();
    }
}
