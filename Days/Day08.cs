using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day08() : Day<(string seed, int start, int length)>(8) {
    public override (string, int, int) ParseInput() {
        List<string> lines = ParseLines(InputFile);
        string seed = lines[0].Split()[1];
        int start = int.Parse(lines[1].Split(':')[1]);
        int length = int.Parse(lines[2].Split(':')[1]);

        return (seed, start, length);
    }

    public override object PartOne((string seed, int start, int length) info) {
        int requiredLength = info.start + info.length;
        string extendedSeed = info.seed;
        int appendLength = 1;
        int currentIndex = 0;

        while (extendedSeed.Length < requiredLength) {
            string appendString = new([.. extendedSeed.Substring(currentIndex, appendLength).Reverse()]);
            extendedSeed = $"{extendedSeed}{appendString}";
            currentIndex++;
            appendLength++;
        }

        return extendedSeed.Substring(info.start - 1, info.length);
    }

    public override object PartTwo((string seed, int start, int length) info) {
        long trueStart = info.start - 1 + 100000000000000;
        char[] password = new char[info.length];

        for (int i = 0; i < password.Length; i++) {
            long index = trueStart + i;
            while (index >= info.seed.Length) {
                long offset = index - info.seed.Length;
                long interation = (long)Math.Ceiling((Math.Sqrt(8.0 * (offset + 1) + 1) - 1) / 2);
                long appendStart = info.seed.Length + interation * (interation - 1) / 2;
                long localIndex = index - appendStart;

                index = 2 * interation - 2 - localIndex;
            }

            password[i] = info.seed[(int)index];
        }

        return new string(password);
    }
}
