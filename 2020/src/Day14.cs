using System.Net.Sockets;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

namespace AdventOfCode.Day14;

public class Solution
{
    public object PartOne(string input)
    {
        var lines = input.Split("\n");
        var mask = "";
        Dictionary<ulong, ulong> mem = [];
        var regex = new Regex(@"mem\[(\d+)\] = (\d+)");

        foreach (var line in lines)
        {
            if (line.StartsWith("mask"))
            {
                mask = line[7..];
            }
            else
            {
                var match = regex.Match(line);
                var op1 = ulong.Parse(match.Groups[1].Value);
                var op2 = ulong.Parse(match.Groups[2].Value);

                mem[op1] = ApplyMask(op2, mask);
            }
        }

        return mem.Values.Aggregate((a, b) => a + b);
    }

    public object PartTwo(string input)
    {
        var lines = input.Split("\n");
        var mask = "";
        Dictionary<ulong, ulong> mem = [];
        var regex = new Regex(@"mem\[(\d+)\] = (\d+)");

        foreach (var line in lines)
        {
            if (line.StartsWith("mask"))
            {
                mask = line[7..];
            }
            else
            {
                var match = regex.Match(line);
                var op1 = ulong.Parse(match.Groups[1].Value);
                var op2 = ulong.Parse(match.Groups[2].Value);
                var addresses = GetAddresses(op1, mask);

                foreach (var addr in addresses)
                    mem[addr] = op2;
            }
        }

        return mem.Values.Aggregate((a, b) => a + b);
    }

    IEnumerable<ulong> GetAddresses(ulong addr, string mask)
    {
        int n = 0;

        foreach (var b in mask.Reverse())
        {
            if (b == '1')
                addr |= 1UL << n;
            
            n++;
        }

        return GetAddressesRec(addr, mask, mask.Length - 1);
    }

    IEnumerable<ulong> GetAddressesRec(ulong addr, string mask, int index)
    {
        if (index < 0)
            return [addr];
        
        if (mask[index] == 'X')
        {
            var n = mask.Length - index - 1;

            return GetAddressesRec(addr | 1UL << n, mask, index - 1)
                .Concat(GetAddressesRec(addr & (~(1UL << n)), mask, index - 1));
        }

        return GetAddressesRec(addr, mask, index - 1);
    }

    ulong ApplyMask(ulong x, string mask)
    {
        int n = 0;

        foreach (var b in mask.Reverse())
        {
            if (b == '0')
                x &= ~(1UL << n);
            
            if (b == '1')
                x |= 1UL << n;
            
            n++;
        }

        return x;
    }
}