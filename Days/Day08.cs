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
        int requiredLength = info.start - 1 + info.length;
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
            long passIndex = trueStart + i;
            while (passIndex >= info.seed.Length) {
                long iteration = (long)Math.Ceiling((Math.Sqrt(8 * (passIndex - info.seed.Length + 1) + 1) - 1) / 2);
                long appendIndex = passIndex - (info.seed.Length + iteration * (iteration - 1) / 2);

                passIndex = 2 * iteration - 2 - appendIndex;
            }

            password[i] = info.seed[(int)passIndex];
        }

        return new string(password);
    }
}
