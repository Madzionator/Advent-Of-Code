namespace AdventOfCode2026.Days;

[AocData("example05_1.txt", 4268, 35332647)]
[AocData("input05.txt", 23141, 40354128)]
public class Day05 : Day
{
    public override (object? PartA, object? PartB) Execute(string[] inputLines)
    {
        var buttons = ParseButtons(inputLines.First());

        return (TaskA(buttons), TaskB(buttons));
    }

    private record Button(ButtonType Type, int A, int B);

    private enum ButtonType
    {
        Append,
        Multiply,
        Divide,
        Replace,
        ToOctal,
        Backspace
    }

    private List<Button> ParseButtons(string input) =>
        input.Split(" ").Select(x =>
        {
            if (x.Length == 3)
            {
                return new Button(ButtonType.Append, int.Parse(x[1].ToString()), 0);
            }

            return x[1] switch
            {
                '*' => new Button(ButtonType.Multiply, int.Parse(x[2].ToString()), 0),
                '/' => new Button(ButtonType.Divide, int.Parse(x[2].ToString()), 0),
                'o' => new Button(ButtonType.ToOctal, 0, 0),
                'b' => new Button(ButtonType.Backspace, 0, 0),
                _ => new Button(ButtonType.Replace, int.Parse(x[1].ToString()), int.Parse(x[4].ToString()))
            };

        }).ToList();

    private int PressButton(int screen, Button button)
    {
        var res = button.Type switch
        {
            ButtonType.Append => screen * 10 + button.A,
            ButtonType.Multiply => screen * button.A,
            ButtonType.Divide => screen / button.A,
            ButtonType.Backspace => screen / 10,
            ButtonType.Replace => int.Parse(screen.ToString().Replace((char)('0' + button.A), (char)('0' + button.B))),
            ButtonType.ToOctal => int.Parse(Convert.ToString(screen, 8)),
            _ => throw new ArgumentOutOfRangeException()
        };

        return res >= 10000 ? screen : res;
    }

    private int TaskA(List<Button> buttons)
    {
        var reachableNumbers = new HashSet<int>();

        foreach (var b1 in buttons)
        {
            var screen1 = PressButton(0, b1);
            reachableNumbers.Add(screen1);

            foreach (var b2 in buttons)
            {
                var screen2 = PressButton(screen1, b2);
                reachableNumbers.Add(screen2);

                foreach (var b3 in buttons)
                {
                    var screen3 = PressButton(screen2, b3);
                    reachableNumbers.Add(screen3);
                }
            }
        }

        return reachableNumbers.Sum();
    }

    private int TaskB(List<Button> buttons)
    {
        var reachableNumbers = new HashSet<int>();
        FindReachable(0, buttons, reachableNumbers);

        return reachableNumbers.Sum();
    }

    private void FindReachable(int screen, List<Button> buttons, HashSet<int> visited)
    {
        if (!visited.Add(screen))
            return;

        foreach (var button in buttons)
        {
            var newScreen = PressButton(screen, button);
            FindReachable(newScreen, buttons, visited);
        }
    }
}