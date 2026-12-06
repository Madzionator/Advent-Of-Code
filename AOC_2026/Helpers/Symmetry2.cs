namespace AdventOfCode2026.Helpers;

public static class Symmetry2
{
    // 8 symmetries of a square: 4 rotations + 4 reflections (on [Y, X])
    public static readonly Func<Vector2, Vector2>[] Transforms =
    {
        point => (point.Y,  point.X),
        point => (point.Y, -point.X),
        point => (-point.Y, point.X),
        point => (-point.Y,-point.X),
        point => (point.X,  point.Y),
        point => (point.X, -point.Y),
        point => (-point.X, point.Y),
        point => (-point.X,-point.Y),
    };

    // Rigid transform (symmetry + translation) from 3 anchor pairs
    public static Func<Vector2, Vector2> Match(
        (Vector2 local, Vector2 target) anchor1,
        (Vector2 local, Vector2 target) anchor2,
        (Vector2 local, Vector2 target) anchor3)
    {
        foreach (var symmetry in Transforms)
        {
            var translation = anchor1.target - symmetry(anchor1.local);

            var matchesSecond = symmetry(anchor2.local) + translation == anchor2.target;
            var matchesThird = symmetry(anchor3.local) + translation == anchor3.target;

            if (matchesSecond && matchesThird)
                return point => symmetry(point) + translation;
        }

        throw new InvalidOperationException("No symmetry maps the anchors onto the targets.");
    }
}