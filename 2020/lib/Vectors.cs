namespace AdventOfCode;

public static class NumericExtensions
{
    public static double ToRadians(this double val) =>
        Math.PI / 180.0 * val;

    public static double ToRadians(this int val) =>
        Math.PI / 180.0 * val;
    
    // TODO: implement ToDegrees
}

public record struct Vec2(int X, int Y)
{
    public static Vec2 operator +(Vec2 a, Vec2 b) =>
        new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) =>
        new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 a, int b) =>
        new(a.X * b, a.Y * b);

    public static implicit operator Vec2((int, int) v) =>
        new(v.Item1, v.Item2);

    public override readonly string ToString() =>
        $"({X}, {Y})";
}

public record struct Vec3(int X, int Y, int Z)
{
    public static Vec3 operator +(Vec3 a, Vec3 b) =>
        new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public static Vec3 operator -(Vec3 a, Vec3 b) =>
        new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public static Vec3 operator *(Vec3 a, int x) =>
        new(a.X * x, a.Y * x, a.Z * x);

    public static implicit operator Vec3((int, int, int) v) =>
        new(v.Item1, v.Item2, v.Item3);

    public override readonly string ToString() =>
        $"({X}, {Y}, {Z})";
}

public record struct Vec4(int X, int Y, int Z, int W)
{
    public static Vec4 operator +(Vec4 a, Vec4 b) =>
        new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);

    public static Vec4 operator -(Vec4 a, Vec4 b) =>
        new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);

    public static Vec4 operator *(Vec4 a, int x) =>
        new(a.X * x, a.Y * x, a.Z * x, a.W * x);

    public static implicit operator Vec4((int, int, int, int) v) =>
        new(v.Item1, v.Item2, v.Item3, v.Item4);

    public override readonly string ToString() =>
        $"({X}, {Y}, {Z}, {W})";
}

public record struct Double2(double X, double Y)
{
    public static Double2 operator +(Double2 a, Double2 b) =>
        new(a.X + b.X, a.Y + b.Y);

    public static Double2 operator -(Double2 a, Double2 b) =>
        new(a.X - b.X, a.Y - b.Y);

    public static Double2 operator *(Double2 a, double b) =>
        new(a.X * b, a.Y * b);

    public static implicit operator Double2((double, double) v) =>
        new(v.Item1, v.Item2);

    public Double2 Rotate(double rad)
    {
        var sin = Math.Sin(rad);
        var cos = Math.Cos(rad);

        return (X * cos - Y * sin, X * sin + Y * cos);
    }

    public readonly double GetLength() =>
       Math.Sqrt(X * X + Y * Y);

    public readonly double GetManhattanLength() =>
        Math.Abs(X) + Math.Abs(Y);

    public override readonly string ToString() =>
        $"({X}, {Y})";
}