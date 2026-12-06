using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

enum Op {
    App,
    Mult,
    Div,
    Repl,
    Oct,
    Bksp
}

record Button(Op Operation, int? A, int? B);

class Day05() : Day<List<Button>>(5) {
    public override List<Button> ParseInput() {
        string input = ParseText(InputFile);
        List<string> buttons = [.. input.Split().Select(btn => btn[1..^1])];
        List<Button> parsedButtons = [];

        foreach (string button in buttons) {
            if (button.Length == 1 && char.IsDigit(button[0]))
                parsedButtons.Add(new(Op.App,  int.Parse(button), null));
            else if (button[0] == '*')
                parsedButtons.Add(new(Op.Mult,  int.Parse($"{button[1]}"), null));
            else if (button[0] == '/')
                parsedButtons.Add(new(Op.Div,  int.Parse($"{button[1]}"), null));
            else if (button == "oct")
                parsedButtons.Add(new(Op.Oct, null, null));
            else if (button == "bksp")
                parsedButtons.Add(new(Op.Bksp, null, null));
            else
                parsedButtons.Add(new(Op.Repl, int.Parse($"{button[0]}"), int.Parse($"{button[3]}")));
        }

        return parsedButtons;
    }

    public override object PartOne(List<Button> microwave) {
        HashSet<int> answers = [];

        void RecursePresses(int currentAnswer, int depth) {
            answers.Add(currentAnswer);

            if (depth == 3)
                return;

            foreach (Button button in microwave) {
                int newAnswer = button.Operation switch {
                    Op.App => currentAnswer * 10 + button.A!.Value,
                    Op.Mult => currentAnswer * button.A!.Value,
                    Op.Div => currentAnswer / button.A!.Value,
                    Op.Repl => int.Parse(currentAnswer.ToString().Replace((char)('0' + button.A!.Value), (char)('0' + button.B!.Value))),
                    Op.Oct  => int.Parse(Convert.ToString(currentAnswer, 8)),
                    Op.Bksp => currentAnswer / 10,
                    _ => throw new Exception()
                };
                RecursePresses(newAnswer, depth + 1);
            }
        }

        RecursePresses(0, 0);

        return answers.Sum();
    }

    public override object PartTwo(List<Button> microwave) {
        HashSet<int> answers = [0];
        Queue<int> queue = new();
        queue.Enqueue(0);

        while (queue.Count > 0) {
            int currentAnswer = queue.Dequeue();

            foreach (Button button in microwave) {
                int newAnswer = button.Operation switch {
                    Op.App => currentAnswer * 10 + button.A!.Value,
                    Op.Mult => currentAnswer * button.A!.Value,
                    Op.Div => currentAnswer / button.A!.Value,
                    Op.Repl => int.Parse(currentAnswer.ToString().Replace((char)('0' + button.A!.Value), (char)('0' + button.B!.Value))),
                    Op.Oct  => int.Parse(Convert.ToString(currentAnswer, 8)),
                    Op.Bksp => currentAnswer / 10,
                    _ => throw new Exception()
                };

                if (newAnswer > 9999)
                    continue;

                if (answers.Add(newAnswer))
                    queue.Enqueue(newAnswer);
            }
        }

        return answers.Sum();
    }
}
