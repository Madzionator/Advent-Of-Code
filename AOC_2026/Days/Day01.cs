namespace AdventOfCode2026.Days;

[AocData("example01_1.txt", 186276, 193050)]
[AocData("input01.txt", 183804900, 205555632)]
public class Day01 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var supplyIdsOrderedByQuantity = inputLines
            .Select(int.Parse)
            .GroupBy(id => id)
            .OrderBy(g => g.Count())
            .Select(g => g.Key)
            .ToList();

        var resultA = MultiplyNumbers(supplyIdsOrderedByQuantity.TakeLast(3));
        var resultB = MultiplyNumbers(supplyIdsOrderedByQuantity.Take(3));

        return (resultA, resultB);
    }

    private int MultiplyNumbers(IEnumerable<int> numbers) => numbers.Aggregate(1, (partResult, id) => partResult * id);
}
