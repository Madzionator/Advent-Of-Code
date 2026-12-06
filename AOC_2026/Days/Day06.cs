using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

[AocData("example06_1.txt", 6, "no solution")]
[AocData("input06.txt", 1552, "28,53")]
public class Day06 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var wiresByLight = ParseWires(inputLines);

        return Task(wiresByLight);
    }

    private (int, string) Task(Dictionary<int, HashSet<int>> wiresByLight)
    {
        var lightByPosition = new Dictionary<(int Y, int X), int>();
        var placedLights = new HashSet<int>();

        var sideLength = (int)Math.Sqrt(wiresByLight.Count);

        for (var y = 0; y < sideLength; y++)
            for (var x = 0; x < sideLength; x++)
                ResolveLightAt(y, x);

        var resultA = lightByPosition[(sideLength / 2, sideLength / 2)];

        var light1 = (Vector2)lightByPosition.First(p => p.Value == 1).Key;
        var light2 = (Vector2)lightByPosition.First(p => p.Value == 2).Key;
        var light3 = (Vector2)lightByPosition.First(p => p.Value == 3).Key;
        
        try
        {
            var light2026 = (Vector2)lightByPosition.First(p => p.Value == 2026).Key;
            var mapToTarget = Symmetry2.Match((light1, new Vector2(30, 47)), (light2, new Vector2(59, 29)), (light3, new Vector2(35, 56)));
            var resultB = mapToTarget(light2026);
            return (resultA, $"{resultB.X},{resultB.Y}");
        }
        catch (Exception)
        {
            return (resultA, "no solution");
        }

        void ResolveLightAt(int Y, int X)
        {
            if (X == sideLength - 1 && (Y == 0 || Y == sideLength - 1)) // up/down right corner
            {
                PlaceLight(Y, X, 2, lightByPosition[(Y, X - 1)]);
                return;
            }

            if (Y == 0 || Y == sideLength - 1) // first/last row
            {
                if (X == 0 && Y == 0)
                {
                    PlaceLight(Y, X, 2);
                    return;
                }

                if (X == 0) // left corner in last row
                {
                    PlaceLight(Y, X, 2, lightByPosition[(Y - 1, X)]);
                    return;
                }

                PlaceLight(Y, X, 3, lightByPosition[(Y, X - 1)]);
                return;
            }

            // middle rows
            if (X == 0)
                PlaceLight(Y, X, 3, lightByPosition[(Y - 1, X)]);
            else if (X == sideLength - 1)
                PlaceLight(Y, X, 3, lightByPosition[(Y - 1, X)], lightByPosition[(Y, X - 1)]);
            else
                PlaceLight(Y, X, 4, lightByPosition[(Y - 1, X)], lightByPosition[(Y, X - 1)]);
        }

        void PlaceLight(int y, int x, int wireCount, params int[] requiredWires)
        {
            var light = wiresByLight.First(p 
                => p.Value.Count == wireCount 
                   && requiredWires.All(p.Value.Contains) 
                   && !placedLights.Contains(p.Key));

            lightByPosition[(y, x)] = light.Key;
            placedLights.Add(light.Key);
        }

    }

    private Dictionary<int, HashSet<int>> ParseWires(string[] inputLines)
    {
        var wiresByLight = inputLines
            .Select(line => line.Split('-'))
            .ToDictionary(
                parts => int.Parse(parts[0]), 
                parts => parts[1].Split(',').Select(int.Parse).ToHashSet());

        var toAdd = new List<(int Light, int Neighbor)>();

        foreach (var light in wiresByLight)
            toAdd.AddRange(light.Value.Select(neighbor => (light.Key, neighbor)));

        foreach (var link in toAdd)
        {
            if (wiresByLight.ContainsKey(link.Neighbor))
                wiresByLight[link.Neighbor].Add(link.Light);
            else
                wiresByLight.Add(link.Neighbor, [link.Light]);
        }

        return wiresByLight;
    }
}