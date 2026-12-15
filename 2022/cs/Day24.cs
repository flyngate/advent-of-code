using System.Data;
using System.Globalization;
using System.Numerics;

namespace Day24;

using Storm = (char Type, Vector2 Position);

public class Parser
{
    public Map Parse(string[] lines)
    {
        var storms = (from i in Enumerable.Range(0, lines.Length)
                   from j in Enumerable.Range(0, lines[0].Length)
                   where lines[i][j] != '.' && lines[i][j] != '#'
                   select (lines[i][j], new Vector2(i, j))
        ).ToList();
        var rows = lines.Length;
        var cols = lines[0].Length;

        return new Map(storms, rows, cols);
    }
}

public class Map
{
    public List<Storm> Storms;
    public int Rows;
    public int Cols;
    HashSet<Vector2> Occupied = [];

    public Map(List<Storm> storms, int rows, int cols)
    {
        Storms = storms;
        Rows = rows;
        Cols = cols;

        foreach (var storm in storms)
            Occupied.Add(storm.Position);
    }

    public bool Contains(Vector2 position)
    {
        if (position == new Vector2(0, 1) || position == new Vector2(Rows - 1, Cols - 2))
            return false;

        if (position.X <= 0 || position.Y <= 0 || position.X >= Rows - 1 || position.Y >= Cols - 1)
            return true;

        return Occupied.Contains(position);
    }

    public char GetValueOrDefault(Vector2 position, char defaultValue)
    {
        if (position == new Vector2(0, 1) || position == new Vector2(Rows - 1, Cols - 2))
            return defaultValue;

        if (position.X <= 0 || position.Y <= 0 || position.X >= Rows - 1 || position.Y >= Cols - 1)
            return '#';

        foreach (var storm in Storms)
            if (storm.Position == position)
                return storm.Type;

        return defaultValue;
    }

    public Map Advance()
    {
        List<Storm> nextStorms = [];

        foreach (var storm in Storms)
        {
            var (type, position) = storm;

            var nextPosition = type switch {
                '^' => new Vector2(position.X - 1, position.Y),
                'v' => new Vector2(position.X + 1, position.Y),
                '<' => new Vector2(position.X, position.Y - 1),
                _ => new Vector2(position.X, position.Y + 1),
            };

            if (nextPosition.X < 1)
                nextPosition.X = Rows - 2;

            if (nextPosition.Y < 1)
                nextPosition.Y = Cols - 2;

            if (nextPosition.X >= Rows - 1)
                nextPosition.X = 1;

            if (nextPosition.Y >= Cols - 1)
                nextPosition.Y = 1;
            
            nextStorms.Add((type, nextPosition));
        }

        return new Map(nextStorms, Rows, Cols);
    }

    // public override int GetHashCode()
    // {
    //     int hashCode = 0;

    //     foreach (var storm in Storms)
    //         hashCode = HashCode.Combine(hashCode, storm.GetHashCode());

    //     return hashCode;
    // }

    // public override string ToString()
    // {
    //     var lines = new string[Rows];

    //     for (int i = 0; i < Rows; i++)
    //         for (int j = 0; j < Cols; j++)
    //         {
    //             lines[i] += GetValueOrDefault(new Vector2(i, j), '.');
    //         }

    //     return string.Join("\n", lines);
    // }
}

record State(int Minute, Vector2 Player)
{
    static Vector2[] Directions = [
        new Vector2(0, 0),
        new Vector2(1, 0),
        new Vector2(-1, 0),
        new Vector2(0, 1),
        new Vector2(0, -1),
    ];

    public static List<Map> MapList = [];

    public IEnumerable<State> GetAdjacentStates()
    {
        var nextMap = MapList[Minute + 1];

        foreach (var direction in Directions)
        {
            var nextPosition = Player + direction;

            if (!nextMap.Contains(nextPosition))
                yield return new State(Minute + 1, nextPosition);
        }
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Minute, Player.GetHashCode());
    }
}

public class PartOne
{
    public long Solve(Map map)
    {
        List<Map> mapList = [map];

        for (int i = 0; i < 1000; i++)
            mapList.Add(mapList.Last().Advance());
        
        State.MapList = mapList;

        var start = new State(0, new Vector2(0, 1));
        var endPosition = new Vector2(map.Rows - 1, map.Cols - 2);
        // var queue = new PriorityQueue<State, int>();
        // var distMap = new Dictionary<State, int>();
        var queue = new Queue<State>();
        var seen = new HashSet<State>();

        queue.Enqueue(start);
        seen.Add(start);

        for (int minute = 0; minute < 1000; minute++)
        {
            var amount = queue.Count;

            for (int i = 0; i < amount; i++)
            {
                var state = queue.Dequeue();

                foreach (var adj in state.GetAdjacentStates())
                {
                    if (adj.Player == endPosition)
                        return minute + 1;

                    if (!seen.Contains(adj))
                    {
                        queue.Enqueue(adj);
                        seen.Add(adj);
                    }
                }
            }
        }

        return 0;
    }

    (int, State) Bfs()
    {

    }

}