using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day02() : Day<string>(2) {
    const string sequence = "roygbv";

    public override string ParseInput() {
        return ParseText(InputFile);
    }

    private static IEnumerable<char> ColorGenerator(string sequence) {
        int index = 0;

        while (true) {
            yield return sequence[index];
            index = (index + 1) % sequence.Length;
        }
    }

    public override object PartOne(string program) {
        int result = 0;
        IEnumerator<char> colors = ColorGenerator(sequence).GetEnumerator();

        colors.MoveNext();
        foreach (char c in program) {
            while (true) {
                colors.MoveNext();
                result++;
                if (c == colors.Current)
                    break;
            }
        }

        return result;
    }

    public override object PartTwo(string program) {
        int result = 0;
        List<char> remainingOptions = [.. program];
        IEnumerator<char> colors = ColorGenerator(sequence).GetEnumerator();

        colors.MoveNext();
        while (remainingOptions.Count > 0) {
            int currentIndex = sequence.IndexOf(colors.Current);
            char bestChoice = '\0';

            for (int offset = 0; offset < sequence.Length; offset++) {
                int targetIndex = (currentIndex - offset + sequence.Length) % sequence.Length;
                char candidate = sequence[targetIndex];

                if (remainingOptions.Contains(candidate)) {
                    bestChoice = candidate;
                    break;
                }
            }

            remainingOptions.Remove(bestChoice);

            do {
                colors.MoveNext();
                result++;
            } while (colors.Current != bestChoice);
        }

        return result;
    }
}
