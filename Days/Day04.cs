using static AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

class Day04() : Day<List<string>>(4) {
    public override List<string> ParseInput() {
        return ParseLines(InputFile);
    }

    public override object PartOne(List<string> barcodes) {
        List<string> optimizedBarcodes = [];

        foreach (string barcode in barcodes) {
            int chunkSize = Math.Max(1, barcode.Where(c => c != '?').Distinct().Count());
            char[] optimized = [];

            while (chunkSize <= barcode.Length) {
                bool conflict = false;
                int remainder = barcode.Length % chunkSize;
                int paddedLength = remainder == 0 ? barcode.Length : barcode.Length + (chunkSize - remainder);

                List<string> chunks = [.. barcode.PadRight(paddedLength, '?').Chunk(chunkSize).Select(c => new string(c))];
                optimized = new char[chunkSize];

                for (int i = 0; i < chunkSize; i++) {
                    List<char> columnChars = [.. chunks.Select(c => c[i]).Where(ch => ch != '?').Distinct()];

                    if (columnChars.Count > 1) {
                        conflict = true;
                        break;
                    }
                    optimized[i] = columnChars.Count == 1 ? columnChars[0] : '?';
                }

                if (!conflict)
                    break;
                chunkSize++;
            }
            optimizedBarcodes.Add(new string(optimized));
        }

        return optimizedBarcodes.Sum(bc => bc.Length);
    }

    public override object PartTwo(List<string> barcodes) {
        string giantBarcode = string.Concat(barcodes);

        return PartOne([giantBarcode]);
    }
}
