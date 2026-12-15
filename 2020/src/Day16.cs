using System.Data;
using System.Text.RegularExpressions;

namespace AdventOfCode.Day16;

record struct Rule(string Name, (int, int) Range1, (int, int) Range2)
{
    public readonly override string ToString() =>
        $"{Name}:{Range1}:{Range2}";
}

public class Solution
{
    readonly HashSet<string> InvalidUsedRules = [];

    public object PartOne(string input)
    {
        var (rules, _, otherTickets) = Parse(input);

        return otherTickets
            .SelectMany(ticket => ticket.Where(value => !IsValidValue(rules, value)))
            .Sum();
    }

    public object PartTwo(string input)
    {
        var (rules, yourTicket, otherTickets) = Parse(input);
        var validTickets = otherTickets
            .Where(ticket => ticket.All(value => IsValidValue(rules, value)))
            .ToArray();
        var matchedRules = MatchRules([.. rules], [], validTickets)!;
        var result = 1L;

        for (int i = 0; i < matchedRules.Length; i++)
            if (matchedRules[i].Name.StartsWith("departure"))
                result *= yourTicket[i];

        return result;
    }

    (Rule[], int[], int[][]) Parse(string input)
    {
        var ruleRegex = new Regex(@"(.+): (\d+)-(\d+) or (\d+)-(\d+)");
        var blocks = input.Split("\n\n");
        var lines0 = blocks[0].Split("\n");
        var lines1 = blocks[1].Split("\n");
        var lines2 = blocks[2].Split("\n");
        List<Rule> rules = [];

        foreach (var line in lines0)
        {
            var match = ruleRegex.Match(line);
            var groups = match.Groups;
            var rule = new Rule(
                groups[1].Value,
                (int.Parse(groups[2].Value), int.Parse(groups[3].Value)),
                (int.Parse(groups[4].Value), int.Parse(groups[5].Value))
            );

            rules.Add(rule);
        }

        var yourTicket = lines1[1].Split(",").Select(int.Parse).ToArray();

        List<int[]> otherTickets = [];

        foreach (var line in lines2.Skip(1))
        {
            var ticket = line.Split(",").Select(int.Parse).ToArray();

            otherTickets.Add(ticket);
        }

        return ([..rules], yourTicket, [..otherTickets]);
    }

    bool IsValidValue(Rule[] rules, int value) =>
        rules.Any(rule => IsRuleMatchesValue(rule, value));

    bool RangeIncludes((int, int) range, int value) =>
        range.Item1 <= value && value <= range.Item2;

    Rule[]? MatchRules(Rule[] rules, Rule[] usedRules, int[][] tickets)
    {
        var usedRulesKey = string.Join(',', usedRules.OrderBy(r => r.Range1.Item1));

        if (InvalidUsedRules.Contains(usedRulesKey))
            return null;

        if (rules.Length == usedRules.Length)
            return [];

        var fieldPosition = usedRules.Length;
        var fieldValues = tickets.Select(t => t[fieldPosition]).ToArray();

        foreach (var rule in rules)
        {
            if (usedRules.Contains(rule))
                continue;

            if (IsRuleMatchesValues(rule, fieldValues))
            {
                var matchedRules = MatchRules(rules, [..usedRules.Append(rule)], tickets);

                if (matchedRules != null)
                    return [..matchedRules.Prepend(rule)];
            }
        }

        InvalidUsedRules.Add(usedRulesKey);

        return null;
    }

    bool IsRuleMatchesValue(Rule rule, int value) =>
        RangeIncludes(rule.Range1, value) || RangeIncludes(rule.Range2, value);

    bool IsRuleMatchesValues(Rule rule, IEnumerable<int> values) =>
        values.All(value => IsRuleMatchesValue(rule, value));
}
