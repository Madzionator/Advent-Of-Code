namespace AdventOfCode2026.Days;

[AocData("example08_1.txt", "dceacbed", "edebcaac")]
[AocData("input08.txt", "fhbfdbswfdtvswfh", "ssbdfhbtvfwsbdhb")]
public class Day08 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var parts = inputLines.Select(line => line.Split(": ")[1]).ToList();

        var seed = parts[0];
        var passStart = int.Parse(parts[1]);
        var passLength = int.Parse(parts[2]);

        var a = Solve(seed, passStart, passLength);
        var b = Solve(seed, 100_000_000_000_000 + passStart, passLength);

        return (a, b);
    }

    private string Solve(string seed, long passStart, int passLength)
    {
        var result = "";

        for (var p = passStart; p < passStart+passLength; p++)
        {
            result += GetLetterFromPosition(seed, p);
        }

        return result;
    }

    private char GetLetterFromPosition(string seed, long p)
    {
        while (p > seed.Length)
        {
            var n = GetN(seed.Length, p);
            var offset = p - (seed.Length + n * (n - 1) / 2) - 1;
            p = 2 * n - 1 - offset ;
        }

        return seed[(int)p - 1];
    }

    private long GetN(long seedLength, long p)
    {
        var n = (long)((-1 + Math.Sqrt(1 + 8.0 * (p - seedLength))) / 2);

        while (seedLength + n * (n + 1) / 2 < p)
            n++;

        while (n > 0 && seedLength + (n - 1) * n / 2 >= p)
            n--;

        return n;
    }
}