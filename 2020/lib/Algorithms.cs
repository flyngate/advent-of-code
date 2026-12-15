namespace AdventOfCode;

public class Gcd
{
    public static long Run(long a, long b) =>
        b == 0 ? a : Run(b, a % b);

    public static int Run(int a, int b) =>
        (int) Run(a, (long) b);

    public static long Run(IEnumerable<long> numbers) =>
        numbers.Aggregate(Run);

    public static int Run(IEnumerable<int> numbers) =>
        numbers.Aggregate(Run);
}

public class Lcm
{
    public static long Run(long a, long b) =>
        a * b / Gcd.Run(a, b);

    public static int Run(int a, int b) =>
        (int) Run(a, (long) b);

    public static long Run(IEnumerable<long> numbers) =>
        numbers.Aggregate(Run);

    public static int Run(IEnumerable<int> numbers) =>
        numbers.Aggregate(Run);
}
