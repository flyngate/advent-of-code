namespace AdventOfCode.Day12;

public class Solution
{
    public object PartOne(string input)
    {
        Double2 position = (0, 0);
        Double2 direction = (1, 0);

        foreach (var (action, value) in Parse(input))
        {
            if (action == 'R')
                direction = direction.Rotate(value.ToRadians());
            
            if (action == 'L')
                direction = direction.Rotate(-value.ToRadians());
            
            if (action == 'F')
                position += direction * value;

            if (action == 'E')
                position += new Double2(1, 0) * value;

            if (action == 'W')
                position += new Double2(-1, 0) * value;

            if (action == 'S')
                position += new Double2(0, 1) * value;

            if (action == 'N')
                position += new Double2(0, -1) * value;
        }

        return position.GetManhattanLength();
    }

    public object PartTwo(string input)
    {
        Double2 position = (0, 0);
        Double2 waypoint = (10, -1);

        foreach (var (action, value) in Parse(input))
        {
            if (action == 'R')
                waypoint = waypoint.Rotate(value.ToRadians());
            
            if (action == 'L')
                waypoint = waypoint.Rotate(-value.ToRadians());
            
            if (action == 'F')
                position += waypoint * value;

            if (action == 'E')
                waypoint += new Double2(1, 0) * value;

            if (action == 'W')
                waypoint += new Double2(-1, 0) * value;

            if (action == 'S')
                waypoint += new Double2(0, 1) * value;

            if (action == 'N')
                waypoint += new Double2(0, -1) * value;
        }

        return position.GetManhattanLength();
    }

    IEnumerable<(char, int)> Parse(string input)
    {
        return (
            from line in input.Split("\n")
            select (line[0], int.Parse(line[1..]))
        );
    }
}
