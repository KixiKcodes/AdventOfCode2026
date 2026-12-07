using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day06() : Day<Dictionary<int, HashSet<int>>>(6) {
    public override Dictionary<int, HashSet<int>> ParseInput() {
        Dictionary<int, HashSet<int>> graph = [];

        foreach (string line in ParseLines(InputFile)) {
            int node = int.Parse(line.Split('-')[0]);
            HashSet<int> adjacents = [.. line.Split('-')[1].Split(',').Select(int.Parse)];

            graph.TryAdd(node, []);
            foreach (int adjacent in adjacents) {
                graph.TryAdd(adjacent, []);

                graph[node].Add(adjacent);
                graph[adjacent].Add(node);
            }
        }

        return graph;
    }

    public override object PartOne(Dictionary<int, HashSet<int>> graph) {
        int diagonalUntilCenter = (int)(Math.Sqrt(graph.Count) - 1) / 2;
        int current = graph.First(kvp => kvp.Value.Count == 2).Key;
        HashSet<int> previous = [current];

        for (int i = 0; i < diagonalUntilCenter; i++) {
            int[] innerSides = [.. graph[current].Except(previous)];
            int next = graph[innerSides[0]].Intersect(graph[innerSides[1]]).First(node => node != current);

            previous = [.. innerSides];
            current = next;
        }

        return current;
    }

    public override object PartTwo(Dictionary<int, HashSet<int>> graph) {
        List<KeyValuePair<int, HashSet<int>>> corners = [.. graph.Where(kvp => kvp.Value.Count == 2)];
        int squareSize = (int)Math.Sqrt(graph.Count);
        int[][] grid = new int[squareSize][];
        for (int r = 0; r < squareSize; r++)
            grid[r] = new int[squareSize];

        foreach (var corner in corners) {
            foreach (int nextInRow in corner.Value) {
                HashSet<int> seen = [];
                grid[0][0] = corner.Key;
                grid[0][1] = nextInRow;
                seen.Add(grid[0][0]);
                seen.Add(grid[0][1]);
                for (int c = 2; c < squareSize; c++) {
                    grid[0][c] = graph[grid[0][c - 1]].First(node => !seen.Contains(node) && graph[node].Count <= 3);
                    seen.Add(grid[0][c]);
                }
                for (int r = 1; r < squareSize; r++) {
                    for (int c = 0; c < squareSize; c++) {
                        grid[r][c] = graph[grid[r - 1][c]].First(node => !seen.Contains(node));
                        seen.Add(grid[r][c]);
                    }
                }

                int x1 = 0, y1 = 0;
                int x2 = 0, y2 = 0;
                int x3 = 0, y3 = 0;
                int x2026 = 0, y2026 = 0;
                for (int r = 0; r < squareSize; r++) {
                    for (int c = 0; c < squareSize; c++) {
                        switch (grid[r][c]) {
                            case 1:
                                x1 = c;
                                y1 = r;
                                break;
                            case 2:
                                x2 = c;
                                y2 = r;
                                break;
                            case 3:
                                x3 = c;
                                y3 = r;
                                break;
                            case 2026:
                                x2026 = c;
                                y2026 = r;
                                break;
                        }
                    }
                }

                int offsetX = 47 - x1;
                int offsetY = 30 - y1;
                if (x2 + offsetX == 29 && y2 + offsetY == 59 && x3 + offsetX == 56 && y3 + offsetY == 35)
                    return $"{x2026 + offsetX},{y2026 + offsetY}";

            }
        }

        return null!;
    }
}
