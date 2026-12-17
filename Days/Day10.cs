using System.Collections;
using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day10() : Day<List<List<Grid<char>>>>(10) {
    public override List<List<Grid<char>>> ParseInput() {
        List<string> lines = ParseLines(InputFile);
        List<List<string>> regionLines = [];
        List<List<Grid<char>>> regions = [];
        List<string> currentRegion = [];

        foreach (string line in lines) {
            if (string.IsNullOrWhiteSpace(line)) {
                if (currentRegion.Count > 0) {
                    regionLines.Add(currentRegion);
                    currentRegion = [];
                }
                continue;
            }

            currentRegion.Add(line);
        }

        if (currentRegion.Count > 0)
            regionLines.Add(currentRegion);

        foreach (List<string> region in regionLines) {
            List<Grid<char>> mazes = [];
            int start = 0;

            for (int c = 1; c < region[0].Length; c++) {
                if (!region.All(line => line[c] == '#'))
                    continue;
                List<string> section = [.. region.Select(line => line[start..(c + 1)])];
                mazes.Add(new(section, c => c));
                start = c;
            }
            regions.Add(mazes);
        }

        return regions;
    }

    public override object PartOne(List<List<Grid<char>>> regions) {
        List<int> results = [];

        foreach (var region in regions) {
            List<int> minimumSteps = [];

            foreach(var maze in region) {
                Position start = new(1, 1);
                Position goal = new(maze.Height - 2, maze.Width - 2);
                Queue<(Position, int steps)> queue = [];
                HashSet<Position> seen = [];

                queue.Enqueue((start, 0));
                seen.Add(start);
                while (queue.Count != 0) {
                    var (currentPos, steps) = queue.Dequeue();

                    if (currentPos == goal) {
                        minimumSteps.Add(steps);
                        break;
                    }

                    foreach (Position direction in Positions.CardinalPositions) {
                        Position next = currentPos + direction;

                        if (maze[next.R, next.C] == '#')
                            continue;
                        if (seen.Contains(next))
                            continue;
                        seen.Add(next);
                        queue.Enqueue((next, steps + 1));
                    }
                }
            }

            results.Add(minimumSteps.Sum());
        }

        return results.Aggregate(1L, (a, b) => a * b);
    }

    public override object PartTwo(List<List<Grid<char>>> regions) {
        List<int> results = [];

        foreach (var region in regions) {
            Position start = new(1, 1);
            Position goal = new(region[0].Height - 2, region[0].Width - 2);
            List<int[,]> distances = [.. region.Select(maze => {
                int[,] map = new int[maze.Height, maze.Width];
                for (int r = 0; r < maze.Height; r++)
                    for (int c = 0; c < maze.Width; c++)
                        map[r, c] = int.MaxValue;

                Queue<Position> queue = [];
                queue.Enqueue(goal);
                map[goal.R, goal.C] = 0;

                while (queue.Count != 0) {
                    Position current = queue.Dequeue();

                    foreach (Position direction in Positions.CardinalPositions) {
                        Position next = current + direction;

                        if (maze[next.R, next.C] == '#')
                            continue;
                        if (map[next.R, next.C] != int.MaxValue)
                            continue;
                        map[next.R, next.C] = map[current.R, current.C] + 1;
                        queue.Enqueue(next);
                    }
                }

                return map;
            })];

            PriorityQueue<(Position[] Positions, int Steps), (int Cost, int Heuristic)> queue = new();
            Hashtable seen = new(StructuralComparisons.StructuralEqualityComparer);
            Position[] initial = [.. region.Select(_ => start)];
            int initialHeuristic = distances.Max(d => d[start.R, start.C]);

            queue.Enqueue((initial, 0), (initialHeuristic, initialHeuristic));
            seen[initial] = 0;

            while (queue.Count != 0) {
                var (current, steps) = queue.Dequeue();

                if (steps > (int)seen[current]!)
                    continue;
                if (current.All(pos => pos == goal)) {
                    results.Add(steps);
                    break;
                }

                foreach (Position direction in Positions.CardinalPositions) {
                    Position[] next = new Position[region.Count];
                    int heuristic = 0;

                    for (int i = 0; i < region.Count; i++) {
                        Position destination = current[i] + direction;
                        next[i] = region[i][destination.R, destination.C] == '#' ? current[i] : destination;
                        heuristic = Math.Max(heuristic, distances[i][next[i].R, next[i].C]);
                    }

                    int nextSteps = steps + 1;
                    if (seen[next] is int previousSteps && previousSteps <= nextSteps)
                        continue;
                    seen[next] = nextSteps;
                    queue.Enqueue((next, nextSteps), (nextSteps + heuristic, heuristic));
                }
            }
        }

        return results.Aggregate(1L, (a, b) => a * b);
    }
}
