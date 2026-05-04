
using MongoDB.Driver;
using MovieRatingsApp.Models;
using MovieRatingsApp.Services;
using MovieRatingsApp.Helpers;

Console.OutputEncoding = System.Text.Encoding.UTF8;  // 👈 добави само това
Console.InputEncoding = System.Text.Encoding.UTF8;

// ─── MongoDB Connection ───────────────────────────────────────────────
const string ConnectionString = "mongodb://localhost:27017";
const string DatabaseName = "MovieRatingsDB";

var client = new MongoClient(ConnectionString);
var database = client.GetDatabase(DatabaseName);

var movieService = new MovieService(database);
var ratingService = new RatingService(database);

await DatabaseSeeder.SeedAsync(movieService, ratingService);

// ─── Main Menu ────────────────────────────────────────────────────────
bool running = true;
ConsoleHelper.PrintTitle("🎬  MOVIE RATINGS APP");

while (running)
{
    ConsoleHelper.PrintMenu();

    switch (Console.ReadLine()?.Trim())
    {
        // ── 1. ADD MOVIE ─────────────────────────────────────────────
        case "1":
            {
                ConsoleHelper.PrintSection("ADD MOVIE");
                var movie = new Movie
                {
                    Title = ConsoleHelper.ReadInput("Title"),
                    Genre = ConsoleHelper.ReadInput("Genre"),
                    Year = ConsoleHelper.ReadInt("Year")
                };
                var created = await movieService.CreateMovieAsync(movie);
                ConsoleHelper.PrintSuccess($"Movie added!  ID: {created.Id}");
                break;
            }

        // ── 2. LIST ALL MOVIES ───────────────────────────────────────
        case "2":
            {
                ConsoleHelper.PrintSection("ALL MOVIES");
                var movies = await movieService.GetAllMoviesAsync();
                if (!movies.Any()) { ConsoleHelper.PrintInfo("No movies found."); break; }
                ConsoleHelper.PrintDivider();
                int i = 1;
                foreach (var m in movies)
                    ConsoleHelper.PrintMovieRow(i++, m.Id!, m.Title, m.Genre, m.Year);
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintSuccess($"{movies.Count} movie(s) total.");
                break;
            }

        // ── 3. SEARCH BY TITLE ───────────────────────────────────────
        case "3":
            {
                ConsoleHelper.PrintSection("SEARCH MOVIES");
                var query = ConsoleHelper.ReadInput("Search title");
                var results = await movieService.SearchMoviesByTitleAsync(query);
                if (!results.Any()) { ConsoleHelper.PrintInfo("No results found."); break; }
                ConsoleHelper.PrintDivider();
                int i = 1;
                foreach (var m in results)
                    ConsoleHelper.PrintMovieRow(i++, m.Id!, m.Title, m.Genre, m.Year);
                ConsoleHelper.PrintDivider();
                break;
            }

        // ── 4. UPDATE MOVIE ──────────────────────────────────────────
        case "4":
            {
                ConsoleHelper.PrintSection("UPDATE MOVIE");
                var id = ConsoleHelper.ReadInput("Movie ID to update");
                var existing = await movieService.GetMovieByIdAsync(id);
                if (existing is null) { ConsoleHelper.PrintError("Movie not found."); break; }

                ConsoleHelper.PrintInfo($"Editing: {existing.Title} ({existing.Year})");
                ConsoleHelper.PrintDivider();
                var updated = new Movie
                {
                    Title = ConsoleHelper.ReadInput("New Title"),
                    Genre = ConsoleHelper.ReadInput("New Genre"),
                    Year = ConsoleHelper.ReadInt("New Year")
                };
                bool ok = await movieService.UpdateMovieAsync(id, updated);
                if (ok) ConsoleHelper.PrintSuccess("Movie updated successfully.");
                else ConsoleHelper.PrintError("Update failed.");
                break;
            }

        // ── 5. DELETE MOVIE ──────────────────────────────────────────
        case "5":
            {
                ConsoleHelper.PrintSection("DELETE MOVIE");
                var id = ConsoleHelper.ReadInput("Movie ID to delete");
                bool ok = await movieService.DeleteMovieAsync(id);
                if (ok) ConsoleHelper.PrintSuccess("Movie deleted successfully.");
                else ConsoleHelper.PrintError("Movie not found.");
                break;
            }

        // ── 6. ADD / UPDATE RATING ───────────────────────────────────
        case "6":
            {
                ConsoleHelper.PrintSection("ADD / UPDATE RATING");
                var movieId = ConsoleHelper.ReadInput("Movie ID");
                var movie = await movieService.GetMovieByIdAsync(movieId);
                if (movie is null) { ConsoleHelper.PrintError("Movie not found."); break; }

                ConsoleHelper.PrintInfo($"Rating: {movie.Title} ({movie.Year})");
                ConsoleHelper.PrintDivider();
                var rating = new Rating
                {
                    MovieId = movieId,
                    UserId = ConsoleHelper.ReadInput("Your username"),
                    Score = ConsoleHelper.ReadDouble("Score", 1.0, 10.0),
                    Comment = ConsoleHelper.ReadInput("Comment (optional)")
                };
                var saved = await ratingService.AddRatingAsync(rating);
                ConsoleHelper.PrintSuccess($"Rating saved!  Score: {saved.Score}/10");
                break;
            }

        // ── 7. VIEW RATINGS ──────────────────────────────────────────
        case "7":
            {
                ConsoleHelper.PrintSection("MOVIE RATINGS");
                var movieId = ConsoleHelper.ReadInput("Movie ID");
                var movie = await movieService.GetMovieByIdAsync(movieId);
                if (movie is null) { ConsoleHelper.PrintError("Movie not found."); break; }

                var ratings = await ratingService.GetRatingsByMovieAsync(movieId);
                ConsoleHelper.PrintInfo($"{movie.Title} ({movie.Year})");
                ConsoleHelper.PrintDivider();
                if (!ratings.Any()) { ConsoleHelper.PrintInfo("No ratings yet."); break; }
                foreach (var r in ratings)
                    ConsoleHelper.PrintRatingRow(r.UserId, r.Score, r.Comment);
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintSuccess($"{ratings.Count} rating(s) total.");
                break;
            }

        // ── 8. AVERAGE RATING ────────────────────────────────────────
        case "8":
            {
                ConsoleHelper.PrintSection("AVERAGE RATING");
                var movieId = ConsoleHelper.ReadInput("Movie ID");
                var movie = await movieService.GetMovieByIdAsync(movieId);
                if (movie is null) { ConsoleHelper.PrintError("Movie not found."); break; }

                var avg = await ratingService.GetAverageRatingAsync(movieId);
                if (avg is null)
                    ConsoleHelper.PrintInfo($"{movie.Title} has no ratings yet.");
                else
                    ConsoleHelper.PrintAverageResult(movie.Title, avg.AverageScore, avg.TotalRatings);
                break;
            }

        // ── 9. TOP 5 MOVIES ──────────────────────────────────────────
        case "9":
            {
                ConsoleHelper.PrintSection("TOP 5 MOVIES BY RATING");
                var top = await ratingService.GetTopMoviesAsync(5);
                if (!top.Any()) { ConsoleHelper.PrintInfo("Not enough data yet."); break; }
                ConsoleHelper.PrintDivider();
                int rank = 1;
                foreach (var entry in top)
                {
                    var movie = await movieService.GetMovieByIdAsync(entry.MovieId);
                    var title = movie?.Title ?? $"[ID: {entry.MovieId}]";
                    ConsoleHelper.PrintTopMovieRow(rank++, title, entry.AverageScore, entry.TotalRatings);
                }
                ConsoleHelper.PrintDivider();
                break;
            }

        case "0":
            running = false;
            ConsoleHelper.PrintTitle("Goodbye! 👋");
            break;

        default:
            ConsoleHelper.PrintError("Invalid option. Please try again.");
            break;
    }
}