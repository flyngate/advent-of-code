using System.Text.RegularExpressions;
using Microsoft.Z3;

namespace AdventOfCode.Day10;

record struct Machine(int State, int[] Presses, int[] Joltage);

public class Solution
{
    int Bfs(Machine machine)
    {
        Queue<int> queue = [];
        HashSet<int> seen = [];
        var presses = 0;

        queue.Enqueue(0);
        seen.Add(0);

        while (queue.Count > 0)
        {
            for (var size = queue.Count; size > 0; size--)
            {
                var state = queue.Dequeue();

                foreach (var press in machine.Presses)
                {
                    var nextState = state ^ press;

                    if (nextState == machine.State)
                        return presses + 1;

                    if (!seen.Contains(nextState))
                    {
                        queue.Enqueue(nextState);
                        seen.Add(nextState);
                    }
                }
            }

            presses += 1;
        }

        throw new Exception("!");
    }

    public long PartOne(string input)
    {
        var machines = Parse(input);

        return machines.Select(Bfs).Sum();
    }

    public long PartTwo(string input)
    {
        var machines = Parse(input);

        using var ctx = new Context();

        // Create integer variables
        IntExpr x = ctx.MkIntConst("x");
        IntExpr y = ctx.MkIntConst("y");

        // Create a solver
        Solver solver = ctx.MkSolver();

        // Add constraints:
        // x + y = 10
        solver.Add(ctx.MkEq(ctx.MkAdd(x, y), ctx.MkInt(10)));

        // 2x - y = 3
        solver.Add(
            ctx.MkEq(
                ctx.MkSub(ctx.MkMul(ctx.MkInt(2), x), y),
                ctx.MkInt(3)
            )
        );

        // Check satisfiability
        if (solver.Check() == Status.SATISFIABLE)
        {
            Model model = solver.Model;
            Console.WriteLine($"x = {model.Evaluate(x)}");
            Console.WriteLine($"y = {model.Evaluate(y)}");
        }
        else
        {
            Console.WriteLine("No solution");
        }

        return 0;
    }

    Machine[] Parse(string input)
    {
        return [..input
            .Split("\n")
            .Select(line  => {
                var groups = Regex.Match(line, @"\[(.+)\] (.+) \{(.+)\}").Groups;

                var dest = groups[1]
                    .Value
                    .ToArray()
                    .Reverse()
                    .Select(c => c == '.' ? 0 : 1)
                    .Aggregate((acc, x) => acc * 2 + x);

                var presses = groups[2]
                    .Value
                    .Split(" ")
                    .Select(d =>
                        d[1..^1]
                        .Split(",")
                        .Select(int.Parse)
                        .Aggregate(0, (acc, x) => acc + (1 << x))
                    ).ToArray();

                var joltage = groups[3].Value
                    .Split(",")
                    .Select(int.Parse)
                    .ToArray();

                return new Machine(dest, presses, joltage);
            })
        ];
    }
}
