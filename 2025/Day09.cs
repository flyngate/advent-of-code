using System.Formats.Asn1;
using System.Numerics;

namespace AdventOfCode.Day09;

record struct Rectangle(double Top, double Left, double Bottom, double Right)
{
    public readonly double Area() =>
        (Bottom - Top + 1) * (Right - Left + 1);
}

public class Solution
{
    static Rectangle GetRectangleFromPoints(Complex a, Complex b)
    {
        return new Rectangle(
            Math.Min(a.Real, b.Real),
            Math.Min(a.Imaginary, b.Imaginary),
            Math.Max(a.Real, b.Real),
            Math.Max(a.Imaginary, b.Imaginary)
        );
    }

    static IEnumerable<Rectangle> GetRectangles(Complex[] tiles)
    {
        return (
            from i in Enumerable.Range(0, tiles.Length)
            from j in Enumerable.Range(i + 1, tiles.Length - i - 1)
            let rect = GetRectangleFromPoints(tiles[i], tiles[j])
            orderby rect.Area() descending
            select rect
        );
    }

    IEnumerable<Rectangle> GetBoundaries(Complex[] tiles)
    {
        return (
            from pair in tiles.Zip(tiles.Prepend(tiles.Last()))
            select GetRectangleFromPoints(pair.First, pair.Second)
        );
    }

    // aabb collision detection
    // https://kishimotostudios.com/articles/aabb_collision/
    bool HasCollision(Rectangle a, Rectangle b)
    {
        return !(
            a.Right <= b.Left ||
            a.Left >= b.Right ||
            a.Bottom <= b.Top ||
            a.Top >= b.Bottom
        );
    }

    public long PartOne(string input)
    {
        var tiles = Parse(input);

        return (long) GetRectangles(tiles).First().Area();
    }

    public long PartTwo(string input)
    {
        var tiles = Parse(input);
        var boundaries = GetBoundaries(tiles);

        return (long) (
            from rect in GetRectangles(tiles)
            where boundaries.All(b => !HasCollision(b, rect))
            select rect
        ).First().Area(); 
    }

    Complex[] Parse(string input)
    {
        return [..input
            .Split("\n")
            .Select(line => line.Split(",").Select(int.Parse).ToArray())
            .Select(pair => new Complex(pair[0], pair[1]))
        ];
    }
}
