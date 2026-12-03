using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

[AocData("example03_1.txt", 1, 5)]
[AocData("input03.txt", 294, 1317)]
public class Day03 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var trees = inputLines
            .SelectMany((line, y) => line.Select((c, x) => new { y, x, c }))
            .Where(position => position.c == '#')
            .Select(tree => new Vector2(tree.y, tree.x))
            .ToHashSet();

        return (TaskA(trees), TaskB(trees));
    }

    private int TaskA(HashSet<Vector2> trees)
    {
        var squares = 0;

        foreach (var currentTree in trees)
        {
            var rightNeighbors = trees.Where(t => t.Y == currentTree.Y && t.X > currentTree.X).ToList();
            foreach (var rightTree in rightNeighbors)
            {
                var side = rightTree.X - currentTree.X;
                if (trees.Contains((currentTree.Y + side, currentTree.X)) 
                    && trees.Contains((currentTree.Y + side, currentTree.X + side)))
                {
                    squares++;
                }
            }
        }

        return squares;
    }

    private int TaskB(HashSet<Vector2> trees)
    {
        var pairOfSquares = 0;

        foreach (var firstTree in trees.ToList())
        {
            foreach (var secondTree in trees)
            {
                if (firstTree == secondTree )
                    continue;

                var dx = secondTree .X - firstTree.X;
                var dy = secondTree .Y - firstTree.Y;

                var thirdTreeCw = secondTree  + (dx, -dy);
                var fourthTreeCw = thirdTreeCw  + (-dy, -dx);

                if (trees.Contains(thirdTreeCw ) && trees.Contains(fourthTreeCw ))
                {
                    pairOfSquares++;
                }

                var thirdTreeCcw = secondTree  + (-dx, dy);
                var fourthTreeCcw = thirdTreeCcw  + (-dy, -dx);

                if (trees.Contains(thirdTreeCcw ) && trees.Contains(fourthTreeCcw ))
                {
                    pairOfSquares++;
                }
            }

            trees.Remove(firstTree);
        }

        return pairOfSquares / 2;
    }
}