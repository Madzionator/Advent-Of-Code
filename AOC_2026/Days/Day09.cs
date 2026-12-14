using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

[AocData("example09_1.txt", 290521L, 662985L)]
[AocData("example09_2.txt", 1853455L, 2663193L)]
[AocData("input09.txt", 7976009703L, 8752893467L)] //~ 25s
public class Day09 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var mainboard = inputLines.ToCharMatrix();
        return (TaskA(mainboard), TaskB(mainboard));
    }

    private long TaskA(char[,] mainboard)
    {
        var maxL = mainboard.GetLength(0) - 1;
        FillCertainTraces(mainboard, maxL);

        return CountMicrosecondsToPrint(mainboard, maxL);
    }

    private long TaskB(char[,] mainboard)
    {
        var maxL = mainboard.GetLength(0) - 1;

        var board = mainboard.CopyMatrix();
        var solved = FillGridAsSingleCircuit(board, maxL)
            ?? throw new InvalidOperationException("No single-loop solution found.");

        return CountMicrosecondsToPrint(solved, maxL);
    }

    private long CountMicrosecondsToPrint(char[,] mainboard, int maxL)
    {
        var microseconds = 0L;
        for (var y = 0; y <= maxL; y++)
        for (var x = 0; x <= maxL; x++)
        {
            if (mainboard[y, x] is '.' or '#')
                continue;

            var positionFactor = 1 + y + x * 1000;
            var baseCost = mainboard[y, x] switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 1
            };

            microseconds += baseCost * positionFactor;
        }

        return microseconds;
    }

    private bool FillCertainTraces(char[,] mainboard, int maxL)
    {
        bool progress;
        do
        {
            progress = false;

            for (var y = 0; y <= maxL; y++)
            for (var x = 0; x <= maxL; x++)
            {
                if (mainboard[y, x] != '.')
                    continue;

                var options = CandidatesForPosition(mainboard, new Vector2(y, x), maxL);
                if (options.Count == 0)
                    return false; // dead end

                if (options.Count == 1)
                {
                    mainboard[y, x] = options[0];
                    progress = true;
                }
            }
        } while (progress);

        return true;
    }

    private static readonly Dictionary<char, Direction2[]> Shapes = new()
    {
        ['|'] = [Direction.Up, Direction.Down],
        ['-'] = [Direction.Left, Direction.Right],
        ['F'] = [Direction.Down, Direction.Right],
        ['7'] = [Direction.Down, Direction.Left],
        ['L'] = [Direction.Up, Direction.Right],
        ['J'] = [Direction.Up, Direction.Left],
    };

    private List<char> CandidatesForPosition(char[,] mainboard, Vector2 pos, int maxL)
    {
        var mustConnect = new List<Direction2>();
        var cannotConnect = new List<Direction2>();

        foreach (var d in Direction2.Sides)
        {
            var neighbour = TileAt(mainboard, pos.Move(d), maxL);
            if (neighbour == '.')
                continue; // unknown

            if (neighbour != '#' && Shapes[neighbour].Contains(d.Rotate(Rotation.Right180)))
                mustConnect.Add(d);
            else
                cannotConnect.Add(d);
        }

        return Shapes
            .Where(s => mustConnect.All(s.Value.Contains) && !cannotConnect.Any(s.Value.Contains))
            .Select(s => s.Key)
            .ToList();
    }

    private char[,]? FillGridAsSingleCircuit(char[,] mainboard, int maxL)
    {
        if (!FillCertainTraces(mainboard, maxL))
            return null;

        var (hasCircuit, coversEverything) = InspectCircuit(mainboard, maxL);
        if (hasCircuit && !coversEverything)
            return null;

        var (py, px) = mainboard.MinBy(c => c == '.', (y, x) => CandidatesForPosition(mainboard, new Vector2(y, x), maxL).Count);

        if (py < 0)
            return coversEverything ? mainboard : null;

        var pick = new Vector2(py, px);
        foreach (var shape in CandidatesForPosition(mainboard, pick, maxL))
        {
            var next = mainboard.CopyMatrix();
            next[pick.Y, pick.X] = shape;
            if (FillGridAsSingleCircuit(next, maxL) is { } solved)
                return solved;
        }

        return null;
    }

    private (bool HasCircuit, bool CoversEverything) InspectCircuit(char[,] board, int maxL)
    {
        var total = board.Count(c => c != '#');
        var visited = new bool[maxL + 1, maxL + 1];

        for (var y = 0; y <= maxL; y++)
        for (var x = 0; x <= maxL; x++)
        {
            if (board[y, x] is '#' or '.' || visited[y, x])
                continue;

            var length = CircuitLengthFrom(board, new Vector2(y, x), visited);
            if (length > 0)
                return (true, length == total);
        }

        return (false, false);
    }

    private int CircuitLengthFrom(char[,] board, Vector2 start, bool[,] visited)
    {
        visited[start.Y, start.X] = true;
        var previous = start;
        var current = ConnectedCells(board, start)[0];
        var length = 1;

        while (current != start)
        {
            if (board[current.Y, current.X] is '#' or '.')
                return 0;

            visited[current.Y, current.X] = true;
            length++;
            var exits = ConnectedCells(board, current);
            var next = exits[0] == previous ? exits[1] : exits[0];
            previous = current;
            current = next;
        }

        return length;
    }

    private static List<Vector2> ConnectedCells(char[,] board, Vector2 pos) 
        => Shapes[board[pos.Y, pos.X]].Select(d => pos.Move(d)).ToList();

    // Tile at pos, treating everything off the edge as an obstruction.
    private static char TileAt(char[,] board, Vector2 pos, int maxL)
        => pos.Y < 0 || pos.X < 0 || pos.Y > maxL || pos.X > maxL ? '#' : board[pos.Y, pos.X];
}
