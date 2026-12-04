using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day01() : Day<Dictionary<int, int>>(1) {
    public override Dictionary<int, int> ParseInput() {
        List<string> lines = ParseLines(InputFile);
        Dictionary<int, int> idFrequencies = [];

        foreach (string line in lines) {
            int id = int.Parse(line);
            if (!idFrequencies.TryGetValue(id, out int value))
                idFrequencies.Add(id, 1);
            else
                idFrequencies[id] = ++value;
        }
        return idFrequencies;
    }

    public override object PartOne(Dictionary<int, int> idFrequencies) {
        List<KeyValuePair<int, int>> sortedIds = [.. idFrequencies.OrderByDescending(key => key.Value)];

        return sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;
    }

    public override object PartTwo(Dictionary<int, int> idFrequencies) {
        List<KeyValuePair<int, int>> sortedIds = [.. idFrequencies.OrderBy(key => key.Value)];

        return sortedIds[0].Key * sortedIds[1].Key * sortedIds[2].Key;
    }
}
