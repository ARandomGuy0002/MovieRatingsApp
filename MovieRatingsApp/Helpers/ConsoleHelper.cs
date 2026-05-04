namespace MovieRatingsApp.Helpers;

public static class ConsoleHelper
{
    private const int Width = 60;

    public static void PrintTitle(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine("╔" + new string('═', Width - 2) + "╗");
        Console.WriteLine("║" + Center(title, Width - 2) + "║");
        Console.WriteLine("╚" + new string('═', Width - 2) + "╝");
        Console.ResetColor();
    }

    public static void PrintSection(string title)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine();
        Console.WriteLine("┌" + new string('─', Width - 2) + "┐");
        Console.WriteLine("│" + Center(title, Width - 2) + "│");
        Console.WriteLine("└" + new string('─', Width - 2) + "┘");
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✔  {message}");
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✘  {message}");
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  •  {message}");
        Console.ResetColor();
    }

    public static void PrintDivider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('─', Width - 4));
        Console.ResetColor();
    }

    public static void PrintMovieRow(int index, string id, string title, string genre, int year)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"  {index,2}. ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{title,-28}");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.Write($"{genre,-12}");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"{year}");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"      ID: {id}");
        Console.ResetColor();
    }

    public static void PrintRatingRow(string user, double score, string comment)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"  {user,-15}");
        PrintStars(score);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  \"{comment}\"");
        Console.ResetColor();
    }

    public static void PrintTopMovieRow(int rank, string title, double avg, int votes)
    {
        string medal = rank switch { 1 => "🥇", 2 => "🥈", 3 => "🥉", _ => $" {rank}." };
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"  {medal}  {title,-28}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($"★ {avg:F1}");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  ({votes} votes)");
        Console.ResetColor();
    }

    public static void PrintAverageResult(string title, double avg, int total)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n  {title}");
        PrintDivider();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("  Rating: ");
        PrintStars(avg);
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"  Score:  {avg:F2} / 10");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  Votes:  {total} rating{(total != 1 ? "s" : "")}");
        Console.ResetColor();
    }

    private static void PrintStars(double score)
    {
        int filled = (int)Math.Round(score / 2);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(new string('★', filled));
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write(new string('☆', 5 - filled));
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($" {score:F1}  ");
    }

    public static void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('─', Width - 4));
        Console.ResetColor();

        var items = new[]
        {
            ("1", "Add Movie"),
            ("2", "List All Movies"),
            ("3", "Search Movie by Title"),
            ("4", "Update Movie"),
            ("5", "Delete Movie"),
            ("6", "Add / Update Rating"),
            ("7", "View Ratings for a Movie"),
            ("8", "Average Rating for a Movie"),
            ("9", "Top 5 Movies by Rating"),
            ("0", "Exit"),
        };

        foreach (var (key, label) in items)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  [{key}]");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  {label}");
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  " + new string('─', Width - 4));
        Console.ResetColor();
        Console.Write("\n  Choice: ");
    }

    public static string ReadInput(string prompt)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.Write($"  {prompt}: ");
        Console.ForegroundColor = ConsoleColor.White;
        var input = Console.ReadLine() ?? string.Empty;
        Console.ResetColor();
        return input;
    }

    public static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"  {prompt} ({min}-{max}): ");
            Console.ForegroundColor = ConsoleColor.White;
            if (double.TryParse(Console.ReadLine(), out double value)
                && value >= min && value <= max)
            {
                Console.ResetColor();
                return value;
            }
            PrintError($"Enter a number between {min} and {max}.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"  {prompt}: ");
            Console.ForegroundColor = ConsoleColor.White;
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                Console.ResetColor();
                return value;
            }
            PrintError("Enter a valid integer.");
        }
    }

    private static string Center(string text, int width)
    {
        if (text.Length >= width) return text;
        int total = width - text.Length;
        int left = total / 2;
        int right = total - left;
        return new string(' ', left) + text + new string(' ', right);
    }
}