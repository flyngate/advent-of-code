namespace AdventOfCode;

public class Gcd
{
    public static long Calc(long a, long b) =>
        b == 0 ? a : Calc(b, a % b);

    public static long Calc(long[] numbers) =>
        numbers.Aggregate(Gcd.Calc);
}