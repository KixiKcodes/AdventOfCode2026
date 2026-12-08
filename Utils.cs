namespace AdventOfCode2026;

public static class Utils {
    public readonly record struct Position(int R, int C) {
        public static Position operator +(Position a, Position b) =>
            new(a.R + b.R, a.C + b.C);
    }

    public readonly struct Positions {
        public static readonly Position TopLeft = new(-1, -1);
        public static readonly Position Top = new(-1, 0);
        public static readonly Position TopRight = new(-1, 1);
        public static readonly Position Left = new(0, -1);
        public static readonly Position Right = new(0, 1);
        public static readonly Position BottomLeft = new(1, -1);
        public static readonly Position Bottom = new(1, 0);
        public static readonly Position BottomRight = new(1, 1);

        public static readonly Position[] SoroundingPositions = [
            TopLeft,    Top,    TopRight,
            Left,       /*@*/   Right,
            BottomLeft, Bottom, BottomRight
        ];

        public static readonly Position[] CardinalPositions = [
                  Top,
            Left, /*@*/  Right,
                  Bottom
        ];
    }

    public readonly struct Grid<T> {
        private readonly T[,] cells;
        public int Height { get; }
        public int Width { get; }

        public Grid(IReadOnlyList<string> lines, Func<char, T> converter) {
            Height = lines.Count;
            Width = lines[0].Length;
            cells = new T[Height, Width];

            for (int r = 0; r < Height; r++)
                for (int c = 0; c < Width; c++)
                    cells[r, c] = converter(lines[r][c]);
        }

        public T this[int row, int col] {
            get => cells[row, col];
            set => cells[row, col] = value;
        }

        public bool IsInBounds(Position pos) {
            return pos.R >= 0 && pos.R < Height && pos.C >= 0 && pos.C < Width;
        }

        public void Print() {
            for (int r = 0; r < Height; r++) {
                for (int c = 0; c < Width; c++)
                    Console.Write(cells[r, c]);
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    public struct Matrix {
        private readonly double[,] data;
        public int Rows { get; }
        public int Cols { get; }

        public Matrix(int rows, int cols) {
            Rows = rows;
            Cols = cols;
            data = new double[rows, cols];
        }

        public Matrix(double[,] data) {
            Rows = data.GetLength(0);
            Cols = data.GetLength(1);
            this.data = (double[,])data.Clone();
        }

        public readonly double this[int r, int c] {
            get => data[r, c];
            set => data[r, c] = value;
        }

        public readonly void SwapRows(int a, int b) {
            for (int c = 0; c < Cols; c++)
                (data[a, c], data[b, c]) = (data[b, c], data[a, c]);
        }

        public readonly void ScaleRow(int row, double factor) {
            for (int c = 0; c < Cols; c++)
                data[row, c] *= factor;
        }

        public readonly void AddRows(int target, int source, double factor = 1) {
            for (int c = 0; c < Cols; c++)
                data[target, c] += data[source, c] * factor;
        }

        public Action<int, string, int> AddTerm { get; set; } = (_, _, _) =>
            throw new InvalidOperationException("AddTerm is not defined.");

        public readonly void Print(int augmentedCols = 0) {
            for (int r = 0; r < Rows; r++) {
                Console.Write("[ ");
                for (int c = 0; c < Cols; c++) {
                    if (augmentedCols > 0 && c == Cols - augmentedCols)
                        Console.Write(" | ");
                    Console.Write($"{data[r, c],10:0.####}");
                }
                Console.WriteLine(" ]");
            }
        }
    }

    public static List<string> ParseLines(string inputPath) {
        return [.. File.ReadAllLines(inputPath)];
    }

    public static string ParseText(string inputPath) {
        return File.ReadAllText(inputPath);
    }
}
