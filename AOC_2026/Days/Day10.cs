using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

[AocData("example10_1.txt", 48384L, 11424L)]
[AocData("input10.txt", 43687987200L, 916164000L)]
public class Day10 : Day
{
    private record Robot(Vector2 Start, Dictionary<Vector2, int> DistMap);

    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var regions = ParseRegions(inputLines);

        var regionRobots = regions
            .Select(region => region
                .Where(c => c == '@')
                .Select(start => new Robot(start, DistToShelterMap(region, start)))
                .ToList())
            .ToList();

        var a = TaskA(regionRobots);
        var b = TaskB(regions, regionRobots);

        return (a, b);
    }

    private long TaskA(List<List<Robot>> regionRobots) 
        => regionRobots.Aggregate(1L, (current, robots) => current * robots.Sum(r => r.DistMap[r.Start]));

    private long TaskB(List<char[,]> regions, List<List<Robot>> regionRobots)
    {
        var product = 1L;
        for (var i = 0; i < regions.Count; i++)
            product *= MinStepsMovingTogether(regions[i], regionRobots[i]);

        return product;
    }

    private static int MinStepsMovingTogether(char[,] region, List<Robot> robots)
    {
        int FarthestRobotDistance(List<Vector2> positions)
        {
            var max = 0;
            for (var i = 0; i < positions.Count; i++)
                if (robots[i].DistMap[positions[i]] > max) 
                    max = robots[i].DistMap[positions[i]];

            return max;
        }

        var start = robots.Select(r => r.Start).ToList();
        var queue = new PriorityQueue<(List<Vector2> pos, int steps), int>();
        var best = new Dictionary<string, int> { [Key(start)] = 0 };

        queue.Enqueue((start, 0), FarthestRobotDistance(start));

        while (queue.Count > 0)
        {
            var (positions, steps) = queue.Dequeue();

            if (positions.All(p => region[p.Y, p.X] == 'S'))
                return steps;

            if (steps > best[Key(positions)])
                continue;

            foreach (var dir in Direction2.Sides)
            {
                var next = positions.Select(p =>
                {
                    var np = p.Move(dir);
                    return region[np.Y, np.X] == '#' ? p : np;
                }).ToList();

                var nextSteps = steps + 1;
                var key = Key(next);
                if (nextSteps < best.GetValueOrDefault(key, int.MaxValue))
                {
                    best[key] = nextSteps;
                    queue.Enqueue((next, nextSteps), nextSteps + FarthestRobotDistance(next));
                }
            }
        }

        return -1;
    }

    private static Dictionary<Vector2, int> DistToShelterMap(char[,] region, Vector2 robot)
    {
        var component = new HashSet<Vector2> { robot };
        var queue = new Queue<Vector2>();
        queue.Enqueue(robot);
        var shelter = robot;

        while (queue.Count > 0)
        {
            var p = queue.Dequeue();
            if (region[p.Y, p.X] == 'S') shelter = p;
            foreach (var dir in Direction2.Sides)
            {
                var np = p.Move(dir);
                if (region[np.Y, np.X] != '#' && component.Add(np)) queue.Enqueue(np);
            }
        }

        var dist = new Dictionary<Vector2, int> { [shelter] = 0 };
        queue.Enqueue(shelter);
        while (queue.Count > 0)
        {
            var p = queue.Dequeue();
            foreach (var dir in Direction2.Sides)
            {
                var np = p.Move(dir);
                if (region[np.Y, np.X] != '#' && !dist.ContainsKey(np))
                {
                    dist[np] = dist[p] + 1;
                    queue.Enqueue(np);
                }
            }
        }

        return dist;
    }

    private static string Key(List<Vector2> ps) => string.Join(";", ps.Select(p => $"{p.X},{p.Y}"));

    private List<char[,]> ParseRegions(string[] inputLines)
    {
        var regions = new List<char[,]>();
        var blankLines = inputLines.Select((line, i) => (line, i)).Where(x => x.line == string.Empty).Select(x => x.i).ToList();

        if (inputLines[^1] != string.Empty)
            blankLines.Add(inputLines.Length);

        var lastBlank = -1;
        foreach (var blankLine in blankLines)
        {
            var region = inputLines[(lastBlank + 1)..blankLine].ToCharMatrix();
            regions.Add(region);
            lastBlank = blankLine;
        }

        return regions;
    }
}
