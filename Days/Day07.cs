using System.Numerics;
using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

abstract record Instruction {
    public sealed record Direct(Vector2 Coord) : Instruction;
    public sealed record Relative(Vector2 Offset, string From) : Instruction;
    public sealed record Between(string A, string B) : Instruction;
}

record Location(string Name, Instruction Instruction);

class Day07() : Day<List<Location>>(7) {
    readonly Dictionary<string, Vector2> resolvedLocations = [];

    public override List<Location> ParseInput() {
        List<string> lines = ParseLines(InputFile);
        List<Location> locations = [];

        foreach (string line in lines) {
            string[] parts = line.Split();
            string name = parts[0];
            Instruction? instr = null;

            if (line.Contains("at")) {
                Vector2 coord = new(int.Parse(parts[^1].Split(',')[0]), int.Parse(parts[^1].Split(',')[1]));
                instr = new Instruction.Direct(coord);
            } else if (line.Contains("from")) {
                Vector2 offset = new(int.Parse(parts[2].Split(',')[0]), int.Parse(parts[2].Split(',')[1]));
                instr = new Instruction.Relative(offset, parts[^1]);
            } else if (line.Contains("between")) {
                instr = new Instruction.Between(parts[3], parts[5]);
            }
            locations.Add(new(name, instr!));
        }

        return locations;
    }

    public override object PartOne(List<Location> locations) {
        while (true) {
            int previousCount = resolvedLocations.Count;

            foreach (Location location in locations) {
                string name = location.Name;

                if (resolvedLocations.ContainsKey(name))
                    continue;
                switch (location.Instruction) {
                    case Instruction.Direct direct:
                        resolvedLocations.Add(name, direct.Coord);
                        break;
                    case Instruction.Relative relative:
                        if (resolvedLocations.TryGetValue(relative.From, out Vector2 origin))
                            resolvedLocations.Add(name, origin + relative.Offset);
                        break;
                    case Instruction.Between between:
                        if (resolvedLocations.TryGetValue(between.A, out Vector2 a) && resolvedLocations.TryGetValue(between.B, out Vector2 b))
                            resolvedLocations.Add(name, (a + b) / 2);
                        break;
                }
            }
            if (resolvedLocations.Count == previousCount)
                break;
        }

        return $"{resolvedLocations["SHOVEL"].X},{resolvedLocations["SHOVEL"].Y}";
    }

    public override object PartTwo(List<Location> equations) {
        List<string> variables = [.. equations
            .SelectMany(Location => Location.Instruction switch {
                Instruction.Direct => new[] { Location.Name },
                Instruction.Relative r => [Location.Name, r.From],
                Instruction.Between b => [Location.Name, b.A, b.B],
                _ => throw new Exception()
            })
            .Where(name => !resolvedLocations.ContainsKey(name))
            .Distinct()
        ];
        int rows = equations.Count;
        int cols = variables.Count;
        Matrix matrix = new(rows, cols + 2);

        matrix.AddTerm = (row, name, coefficient) => {
            if (resolvedLocations.TryGetValue(name, out Vector2 point)) {
                matrix[row, cols] -= coefficient * (double)point.X;
                matrix[row, cols + 1] -= coefficient * (double)point.Y;
            } else {
                matrix[row, variables.IndexOf(name)] += coefficient;
            }
        };

        for (int r = 0; r < rows; r++) {
            Location equation = equations[r];

            switch (equation.Instruction) {
                case Instruction.Direct direct:
                    matrix[r, cols] = direct.Coord.X;
                    matrix[r, cols + 1] = direct.Coord.Y;
                    matrix.AddTerm(r, equation.Name, 1);
                    break;
                case Instruction.Relative relative:
                    matrix[r, cols] = relative.Offset.X;
                    matrix[r, cols + 1] = relative.Offset.Y;
                    matrix.AddTerm(r, equation.Name, 1);
                    matrix.AddTerm(r, relative.From, -1);
                    break;
                case Instruction.Between between:
                    matrix.AddTerm(r, equation.Name, 2);
                    matrix.AddTerm(r, between.A, -1);
                    matrix.AddTerm(r, between.B, -1);
                    break;
            }
        }

        List<int> pivots = GaussJordanElimination(matrix, 2);

        int targetCol = variables.IndexOf("X");
        int targetRow = pivots.IndexOf(targetCol);
        int x = (int)Math.Round(matrix[targetRow, cols]);
        int y = (int)Math.Round(matrix[targetRow, cols + 1]);

        return $"{x},{y}";
    }
}
