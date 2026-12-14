namespace AdventOfCode2026;

class Program {
    public static int Main(string[] args) {
        const int MaximumDays = 12; // Halved as of 2025.

        // Input validation
        if (args.Length < 2 || args.Length > 3 || (args.Length == 3 && args[2] != "test")) {
            Console.WriteLine("Usage: aoc <day> <part> [optional \"test\" to solve using the test input]");
            return 1;
        }
        if (!int.TryParse(args[0], out int day) || !int.TryParse(args[1], out int part) || day < 1 || day > MaximumDays || part < 1 || part > 2) {
            Console.WriteLine("Invalid day or part.");
            return 1;
        }
        bool test = args.Length == 3 && args[2] == "test";

        // Day class selection
        IDay? selectedDay = day switch {
            1 => new Days.Day01(),
            2 => new Days.Day02(),
            3 => new Days.Day03(),
            4 => new Days.Day04(),
            5 => new Days.Day05(),
            6 => new Days.Day06(),
            7 => new Days.Day07(),
            8 => new Days.Day08(),
            9 => new Days.Day09(),
            10 => new Days.Day10(),
            // Add days: XX => new Days.DayXX()
            _ => null
        };

        // Puzzle execution
        if (selectedDay is null) {
            Console.WriteLine($"Day {day} has not been implemented.");
            return 1;
        }
        try {
            selectedDay.LoadInput(test);
            if (part == 1)
                Console.WriteLine(selectedDay.PartOne());
            else
                Console.WriteLine(selectedDay.PartTwo());
        } catch (FileNotFoundException e) {
            Console.WriteLine(e.Message);
            return 1;
        }

        return 0;
    }
}
