using AdventOfCode2026.Helpers;

namespace AdventOfCode2026.Days;

[AocData("example04_1.txt", 16, 29)]
[AocData("example04_2.txt", 31, 16)]
[AocData("input04.txt", 7936, 1532)]
public class Day04 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var barcodes = inputLines.Select(line => line.ToCharArray()).ToList();
        var longBarcode = string.Join("", inputLines).ToCharArray();

        return (TaskA(barcodes), TaskB(longBarcode));
    }

    private int TaskA(List<char[]> barcodes) => barcodes.Sum(FindShortestPatternLength);
    private int TaskB(char[] barcode) => FindShortestPatternLength(barcode);

    private int FindShortestPatternLength(char[] barcode)
    {
        for (var patternLength = 1; patternLength < barcode.Length; patternLength++)
        {
            var pattern = barcode[..patternLength];
            var isValid = true;

            for (var i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] == '?')
                {
                    continue;
                }

                var p = i % patternLength;
                if (pattern[p] == '?')
                {
                    pattern[p] = barcode[i];
                    continue;
                }

                if (pattern[p] != barcode[i])
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                return patternLength;
            }
        }

        return barcode.Length;
    }
}