namespace AdventOfCode2026.Days;

[AocData("example07_1.txt", "10185,13797", "not found")]
[AocData("input07.txt", "18890,14567", "10034,12343")]
public class Day07 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var map = new LocationMap(inputLines);
        map.ResolveAliases();

        var solvedCoords = map.CalculateCoordinates();

        var shovel = GetFormattedLocation(solvedCoords, "SHOVEL");
        var x = GetFormattedLocation(solvedCoords, "X");

        return (shovel, x);
    }

    private static string GetFormattedLocation(Dictionary<string, (int X, int Y)> coords, string name) 
        => coords.TryGetValue(name, out var p) ? $"{p.X},{p.Y}" : "not found";

    private sealed record OffsetRule(string Source, string Target, int Dx, int Dy);

    private sealed record BetweenRule(string Middle, string EndA, string EndB);

    private sealed class LocationMap
    {
        private readonly Dictionary<string, (int X, int Y)> _exactLocations = new();
        private List<OffsetRule> _offsetRules = new();
        private List<BetweenRule> _betweenRules = new();

        public LocationMap(string[] lines)
        {
            foreach (var line in lines)
            {
                var parts = line.Split(" is ");
                var name = parts[0];
                var body = parts[1];

                if (body.StartsWith("at"))
                {
                    var n = body[3..].Split(',');
                    _exactLocations[name] = (int.Parse(n[0]), int.Parse(n[1]));
                }
                else if (body.Contains(" from "))
                {
                    var fromParts = body.Split(" from ");
                    var n = fromParts[0].Split(',');
                    _offsetRules.Add(new OffsetRule(fromParts[1], name, int.Parse(n[0]), int.Parse(n[1])));
                }
                else
                {
                    var ends = body.Replace("between ", "").Split(" and ");
                    _betweenRules.Add(new BetweenRule(name, ends[0], ends[1]));
                }
            }
        }

        public void ResolveAliases()
        {
            bool foundSomething;
            do
            {
                foundSomething = false;
                foundSomething |= MergeMidpointsWithSameEndpoints();
                foundSomething |= MergeEndpointsSharingMidpoint();
                foundSomething |= MergeSourcesWithEqualOffset();
                foundSomething |= DeriveOffsetBetweenSources();
                foundSomething |= MergeMirroredMidpoints();
                foundSomething |= DeriveParallelMidpointOffset();
            } while (foundSomething);
        }

        private bool MergeMidpointsWithSameEndpoints()
        {
            for (var i = 0; i < _betweenRules.Count; i++)
                for (var j = i + 1; j < _betweenRules.Count; j++)
                {
                    var a = _betweenRules[i];
                    var b = _betweenRules[j];

                    var sameEndpoints = (a.EndA == b.EndA && a.EndB == b.EndB) ||
                                        (a.EndA == b.EndB && a.EndB == b.EndA);

                    if (sameEndpoints && a.Middle != b.Middle && MergeLocations(a.Middle, b.Middle))
                        return true;
                }

            return false;
        }

        private bool MergeEndpointsSharingMidpoint()
        {
            for (var i = 0; i < _betweenRules.Count; i++)
                for (var j = i + 1; j < _betweenRules.Count; j++)
                {
                    var a = _betweenRules[i];
                    var b = _betweenRules[j];
                    if (a.Middle != b.Middle) continue;

                    var endsA = new[] { a.EndA, a.EndB };
                    var endsB = new[] { b.EndA, b.EndB };
                    var shared = endsA.Intersect(endsB).ToList();
                    if (shared.Count != 1) continue;

                    var otherA = endsA.First(e => e != shared[0]);
                    var otherB = endsB.First(e => e != shared[0]);
                    if (otherA != otherB && MergeLocations(otherA, otherB))
                        return true;
                }

            return false;
        }

        private bool MergeSourcesWithEqualOffset()
        {
            foreach (var group in _offsetRules.GroupBy(o => o.Target))
            {
                var rules = group.ToList();
                for (var i = 0; i < rules.Count; i++)
                    for (var j = i + 1; j < rules.Count; j++)
                    {
                        var a = rules[i];
                        var b = rules[j];
                        if (a.Source != b.Source && a.Dx == b.Dx && a.Dy == b.Dy && MergeLocations(a.Source, b.Source))
                            return true;
                    }
            }

            return false;
        }

        private bool DeriveOffsetBetweenSources()
        {
            foreach (var group in _offsetRules.GroupBy(o => o.Target))
            {
                var rules = group.ToList();
                for (var i = 0; i < rules.Count; i++)
                    for (var j = i + 1; j < rules.Count; j++)
                    {
                        var a = rules[i];
                        var b = rules[j];
                        if (a.Source == b.Source) continue;
                        if (a.Dx == b.Dx && a.Dy == b.Dy) continue;

                        if (AddOffsetRule(b.Source, a.Source, b.Dx - a.Dx, b.Dy - a.Dy))
                            return true;
                    }
            }

            return false;
        }

        private bool MergeMirroredMidpoints()
        {
            var midpointsByEndpoint = MidpointsByEndpoint();
            var hasOffset = OffsetLookup();

            foreach (var rel in _offsetRules)
            {
                if (!midpointsByEndpoint.TryGetValue(rel.Target, out var atTarget)) continue;
                if (!midpointsByEndpoint.TryGetValue(rel.Source, out var atSource)) continue;

                foreach (var (middleAtTarget, farFromTarget) in atTarget)
                    foreach (var (middleAtSource, farFromSource) in atSource)
                    {
                        if (hasOffset(farFromTarget, farFromSource, rel.Dx, rel.Dy) &&
                            MergeLocations(middleAtTarget, middleAtSource))
                            return true;
                    }
            }

            return false;
        }

        private bool DeriveParallelMidpointOffset()
        {
            var midpointsByEndpoint = MidpointsByEndpoint();
            var hasOffset = OffsetLookup();

            foreach (var rel in _offsetRules)
            {
                if (!midpointsByEndpoint.TryGetValue(rel.Target, out var atTarget)) continue;
                if (!midpointsByEndpoint.TryGetValue(rel.Source, out var atSource)) continue;

                foreach (var (middleAtTarget, farFromTarget) in atTarget)
                    foreach (var (middleAtSource, farFromSource) in atSource)
                    {
                        if (hasOffset(farFromSource, farFromTarget, rel.Dx, rel.Dy) &&
                            AddOffsetRule(middleAtSource, middleAtTarget, rel.Dx, rel.Dy))
                            return true;
                    }
            }

            return false;
        }

        private Dictionary<string, List<(string Middle, string FarEnd)>> MidpointsByEndpoint()
        {
            var result = new Dictionary<string, List<(string, string)>>();

            void Add(string endpoint, string middle, string farEnd)
            {
                if (!result.TryGetValue(endpoint, out var list)) result[endpoint] = list = new();
                list.Add((middle, farEnd));
            }

            foreach (var m in _betweenRules)
            {
                Add(m.EndA, m.Middle, m.EndB);
                Add(m.EndB, m.Middle, m.EndA);
            }

            return result;
        }

        private Func<string, string, int, int, bool> OffsetLookup()
        {
            var set = new HashSet<(string, string, int, int)>(
                _offsetRules.Select(o => (o.Source, o.Target, o.Dx, o.Dy)));

            return (from, to, dx, dy) => set.Contains((from, to, dx, dy)) || set.Contains((to, from, -dx, -dy));
        }

        private bool AddOffsetRule(string source, string target, int dx, int dy)
        {
            if (source == target) return false;
            if (_offsetRules.Any(o => o.Source == source && o.Target == target && o.Dx == dx && o.Dy == dy))
                return false;

            _offsetRules.Add(new OffsetRule(source, target, dx, dy));
            return true;
        }

        private bool MergeLocations(string one, string other)
        {
            if (one == other) return false;

            string keep, drop;
            if (other is "SHOVEL" or "X")
            {
                keep = other; drop = one;
            }
            else
            {
                keep = one; drop = other;
            }

            string Rename(string n) => n == drop ? keep : n;

            _offsetRules = _offsetRules
                .Select(o => new OffsetRule(Rename(o.Source), Rename(o.Target), o.Dx, o.Dy))
                .Where(o => o.Source != o.Target)
                .Distinct()
                .ToList();

            _betweenRules = _betweenRules
                .Select(m => new BetweenRule(Rename(m.Middle), Rename(m.EndA), Rename(m.EndB)))
                .ToList();

            if (_exactLocations.TryGetValue(drop, out var p))
            {
                _exactLocations.Remove(drop);
                _exactLocations.TryAdd(keep, p);
            }

            return true;
        }

        public Dictionary<string, (int X, int Y)> CalculateCoordinates()
        {
            var known = new Dictionary<string, (int X, int Y)>(_exactLocations);

            bool progress;
            do
            {
                progress = false;

                foreach (var o in _offsetRules)
                {
                    if (known.TryGetValue(o.Source, out var s) && !known.ContainsKey(o.Target))
                    {
                        known[o.Target] = (s.X + o.Dx, s.Y + o.Dy);
                        progress = true;
                    }
                    else if (known.TryGetValue(o.Target, out var t) && !known.ContainsKey(o.Source))
                    {
                        known[o.Source] = (t.X - o.Dx, t.Y - o.Dy);
                        progress = true;
                    }
                }

                foreach (var m in _betweenRules)
                {
                    var hasMid = known.TryGetValue(m.Middle, out var mid);
                    var hasA = known.TryGetValue(m.EndA, out var a);
                    var hasB = known.TryGetValue(m.EndB, out var b);

                    if (hasA && hasB && !hasMid)
                    {
                        known[m.Middle] = ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
                        progress = true;
                    }
                    else if (hasMid && hasA && !hasB)
                    {
                        known[m.EndB] = (mid.X * 2 - a.X, mid.Y * 2 - a.Y);
                        progress = true;
                    }
                    else if (hasMid && hasB && !hasA)
                    {
                        known[m.EndA] = (mid.X * 2 - b.X, mid.Y * 2 - b.Y);
                        progress = true;
                    }
                }
            } while (progress);

            return known;
        }
    }
}
