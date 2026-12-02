namespace AdventOfCode2026.Days;

[AocData("example02_1.txt", 16, null)]
[AocData("example02_2.txt", null, 32)]
[AocData("input02.txt", 3773, 6151)]
public class Day02 : Day
{
    private static readonly Dictionary<char, int> ColorOrder = new()
    {
        { 'r', 1 },
        { 'o', 2 },
        { 'y', 3 },
        { 'g', 4 },
        { 'b', 5 },
        { 'v', 6 },
    };

    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var program = inputLines.First().ToArray();

        return (TaskA(program), TaskB(program));
    }

    private int TaskA(char[] program)
    {
        var sum = 0;
        var lastColor = 'r';

        foreach (var nextColor in program)
        {
            sum += (ColorOrder[nextColor] - ColorOrder[lastColor] + 5) % 6 + 1;
            lastColor = nextColor;
        }

        return sum;
    }

    private int TaskB(char[] program)
    {
        var counts = program.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        var colorIds = ColorOrder.ToDictionary(kv => kv.Value, kv => kv.Key);

        var currentColor = 'r';
        var sum = 0;
        var step = 6;

        while (counts.Count > 0)
        {
            if (counts.ContainsKey(currentColor))
            {
                sum += (counts[currentColor] - 1) * 6 + step;
                counts.Remove(currentColor);
            }

            var currentColorId = ColorOrder[currentColor];
            for (var i = 1; i < 6; i++)
            {
                var newId = (currentColorId -i + 5) % 6 + 1;
                var newColor = colorIds[newId];
                if (counts.ContainsKey(newColor))
                {
                    currentColor = newColor;
                    step = 6-i;
                    break;
                }
            }
        }

        return sum;
    }
}
