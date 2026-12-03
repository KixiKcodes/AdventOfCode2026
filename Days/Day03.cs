using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day03() : Day<Grid<char>>(3) {
    public override Grid<char> ParseInput() {
        return new(ParseLines(InputFile), c => c);
    }

    public override object PartOne(Grid<char> map) {
        int result = 0;

        for (int r = 0; r < map.Height; r++) {
            for (int c = 0; c < map.Width; c++) {
                if (map[r, c] != '#')
                    continue;
                for (int d = 1; map.IsInBounds(new(r + d, c + d)); d++)
                    if (map[r + d, c] == '#' && map[r, c + d] == '#' && map[r + d, c + d] == '#')
                        result++;
            }
        }

        return result;
    }

    public override object PartTwo(Grid<char> map) {
        int result = 0;
        List<Position> vertices = [];
        
        for (int r = 0; r < map.Height; r++)
            for (int c = 0; c < map.Width; c++)
                if (map[r, c] == '#')
                    vertices.Add(new(r, c));
        
        for (int i = 0; i < vertices.Count; i++) {
            Position p1 = vertices[i];
            for (int j = i + 1; j < vertices.Count; j++) {
                Position p2 = vertices[j];

                if (((p1.R + p2.R) & 1) != ((p1.C + p2.C) & 1))
                    continue;
                Position p3 = new((p1.R + p2.R - (p1.C - p2.C)) / 2, (p1.C + p2.C + (p1.R - p2.R)) / 2);
                Position p4 = new((p1.R + p2.R + (p1.C - p2.C)) / 2, (p1.C + p2.C - (p1.R - p2.R)) / 2);

                if (vertices.Contains(p3) && vertices.Contains(p4))
                    result++;
            }
        }

        return result / 2;
    }
}
