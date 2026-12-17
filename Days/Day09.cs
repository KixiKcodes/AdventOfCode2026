using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day09() : Day<Grid<char>>(9) {
    readonly Dictionary<char, HashSet<Position>> TileConnections = new() {
        { '|', [Positions.Top, Positions.Bottom] },
        { '-', [Positions.Left, Positions.Right] },
        { 'F', [Positions.Bottom, Positions.Right] },
        { '7', [Positions.Bottom, Positions.Left] },
        { 'L', [Positions.Top, Positions.Right] },
        { 'J', [Positions.Top, Positions.Left] },
        { '#', [] }
    };

    readonly Dictionary<char, int> TilePrintTimes = new() {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 }
    };

    public override Grid<char> ParseInput() {
        return new(ParseLines(InputFile), c => c);
    }

    private long CalculatePrintingTime(Grid<char> mainboard) {
        long result = 0;
        for (int r = 0; r < mainboard.Height; r++) {
            for (int c = 0; c < mainboard.Width; c++) {
                if (!TilePrintTimes.ContainsKey(mainboard[r, c]))
                    continue;
                result += TilePrintTimes[mainboard[r, c]] * (1 + r + c * 1000);
            }
        }
        return result;
    }

    public override object PartOne(Grid<char> mainboard) {
        while (true) {
            int tilesUpdated = 0;

            for (int r = 0; r < mainboard.Height; r++) {
                for (int c = 0; c < mainboard.Width; c++) {
                    if (mainboard[r, c] != '.')
                        continue;
                    Position currentPos = new(r, c);
                    HashSet<char> candidates = [.. TileConnections.Keys.Where(t => t != '#')];

                    foreach (Position side in Positions.CardinalPositions) {
                        Position neighbor = currentPos + side;
                        bool required = false;

                        if (mainboard.IsInBounds(neighbor)) {
                            char neighborTile = mainboard[neighbor.R, neighbor.C];
                            if (neighborTile == '.')
                                continue;
                            required = TileConnections[neighborTile].Contains(-side);
                        }
                        candidates.RemoveWhere(tile => TileConnections[tile].Contains(side) != required);
                    }
                    if (candidates.Count != 1)
                        continue;
                    mainboard[r, c] = candidates.First();
                    tilesUpdated++;
                }
            }

            if (tilesUpdated == 0)
                break;
        }

        return CalculatePrintingTime(mainboard);
    }

    public override object PartTwo(Grid<char> mainboard) {
        int tileCount = 0;
        for (int r = 0; r < mainboard.Height; r++)
            for (int c = 0; c < mainboard.Width; c++)
                if (mainboard[r, c] != '#')
                    tileCount++;

        Grid<char>? Solve(Grid<char> board, int index) {
            while (index < board.Width * board.Height) {
                int r = index / board.Width;
                int c = index % board.Width;
                if (board[r, c] == '.')
                    break;
                index++;
            }

            if (index == board.Width * board.Height) {
                Position start = new(0, 0);
                Position p = start;
                Position direction = TileConnections[board[0, 0]].First();
                int steps = 0;

                while (true) {
                    p += direction;
                    steps++;
                    if (!board.IsInBounds(p))
                        return null;
                    char tile = board[p.R, p.C];
                    if (tile is '#' or '.')
                        return null;
                    HashSet<Position> connections = TileConnections[tile];
                    if (!connections.Contains(-direction))
                        return null;
                    if (p == start)
                        return steps == tileCount ? board : null;
                    if (steps > tileCount)
                        return null;
                    direction = connections.First(side => side != -direction);
                }
            }

            Position currentPos = new(index / board.Width, index % board.Width);
            HashSet<char> candidates = [.. TileConnections.Keys.Where(t => t != '#')];
            foreach (Position side in Positions.CardinalPositions) {
                Position neighbor = currentPos + side;
                bool required = false;

                if (mainboard.IsInBounds(neighbor)) {
                    char neighborTile = mainboard[neighbor.R, neighbor.C];
                    if (neighborTile == '.')
                        continue;
                    required = TileConnections[neighborTile].Contains(-side);
                }
                candidates.RemoveWhere(tile => TileConnections[tile].Contains(side) != required);
            }

            foreach (char candidate in candidates) {
                Grid<char> attempt = board.Copy();
                attempt[currentPos.R, currentPos.C] = candidate;
                PartOne(attempt);
                bool earlyLoop = false;
                HashSet<Position> seen = [];

                for (int r = 0; r < attempt.Height && !earlyLoop; r++) {
                    for (int c = 0; c < attempt.Width && !earlyLoop; c++) {
                        if (attempt[r, c] is '#' or '.')
                            continue;
                        Position start = new(r, c);
                        if (!seen.Add(start))
                            continue;
                        Position p = start;
                        Position direction = TileConnections[attempt[r, c]].First();
                        int steps = 0;

                        while (true) {
                            p += direction;
                            steps++;
                            if (!attempt.IsInBounds(p)) {
                                earlyLoop = true;
                                break;
                            }
                            char tile = attempt[p.R, p.C];
                            if (tile == '#') {
                                earlyLoop = true;
                                break;
                            }
                            if (tile == '.')
                                break;
                            HashSet<Position> connections = TileConnections[tile];
                            if (!connections.Contains(-direction)) {
                                earlyLoop = true;
                                break;
                            }
                            if (p == start) {
                                if (steps != tileCount)
                                    earlyLoop = true;
                                break;
                            }
                            seen.Add(p);
                            direction = connections.First(side => side != -direction);
                        }
                    }
                }

                if (earlyLoop)
                    continue;
                Grid<char>? solution = Solve(attempt, index + 1);
                if (solution != null)
                    return solution;
            }

            return null;
        }

        Grid<char> solved = Solve(mainboard, 0) ?? throw new Exception("No solution found.");
        //solved.Print();

        return CalculatePrintingTime(solved);
    }
}
