using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieRatingsApp.Models;
using MovieRatingsApp.Services;

namespace MovieRatingsApp.Helpers;
public static class DatabaseSeeder
{
    public static async Task SeedAsync(MovieService movieService, RatingService ratingService)
    {
        // Check if data already exists — don't seed twice
        var existing = await movieService.GetAllMoviesAsync();
        if (existing.Count > 0) return;

        ConsoleHelper.PrintTitle("Seeding database with sample data...");

        // ── Movies ────────────────────────────────────────────────────
        var movies = new List<Movie>
        {
            new Movie { Title = "Inception",              Genre = "Sci-Fi",   Year = 2010 },
            new Movie { Title = "The Dark Knight",        Genre = "Action",   Year = 2008 },
            new Movie { Title = "Interstellar",           Genre = "Sci-Fi",   Year = 2014 },
            new Movie { Title = "Pulp Fiction",           Genre = "Crime",    Year = 1994 },
            new Movie { Title = "The Shawshank Redemption", Genre = "Drama",  Year = 1994 },
            new Movie { Title = "Forrest Gump",           Genre = "Drama",    Year = 1994 },
            new Movie { Title = "The Matrix",             Genre = "Sci-Fi",   Year = 1999 },
            new Movie { Title = "Gladiator",              Genre = "Action",   Year = 2000 },
        };

        foreach (var movie in movies)
            await movieService.CreateMovieAsync(movie);

        ConsoleHelper.PrintSuccess($"{movies.Count} movies added.");

        // ── Ratings ───────────────────────────────────────────────────
        var users = new[] { "alice", "bob", "charlie", "diana", "evan" };

        var seedRatings = new List<(string Title, string User, double Score, string Comment)>
        {
            ("Inception",               "alice",   9.5, "Mind-blowing plot!"),
            ("Inception",               "bob",     8.0, "Complex but brilliant."),
            ("Inception",               "charlie", 9.0, "Watched it 3 times."),
            ("Inception",               "diana",   7.5, "A bit confusing at first."),

            ("The Dark Knight",         "alice",   10.0, "Best superhero movie ever!"),
            ("The Dark Knight",         "bob",      9.5, "Joker is iconic."),
            ("The Dark Knight",         "charlie",  9.0, "Masterpiece."),
            ("The Dark Knight",         "evan",     8.5, "Heath Ledger was phenomenal."),

            ("Interstellar",            "alice",    9.0, "Visually stunning."),
            ("Interstellar",            "bob",      8.5, "Emotional and epic."),
            ("Interstellar",            "diana",    7.0, "Science was hard to follow."),

            ("Pulp Fiction",            "charlie",  9.5, "Classic Tarantino."),
            ("Pulp Fiction",            "evan",     9.0, "Brilliant storytelling."),
            ("Pulp Fiction",            "bob",      8.0, "Unique style."),

            ("The Shawshank Redemption","alice",   10.0, "Greatest movie of all time."),
            ("The Shawshank Redemption","bob",      9.5, "Incredibly moving."),
            ("The Shawshank Redemption","charlie",  9.0, "Never gets old."),
            ("The Shawshank Redemption","diana",    9.5, "A must-watch."),
            ("The Shawshank Redemption","evan",     8.5, "Powerful story."),

            ("Forrest Gump",            "alice",    9.0, "Life is like a box of chocolates!"),
            ("Forrest Gump",            "bob",      8.5, "Heartwarming."),
            ("Forrest Gump",            "diana",    8.0, "Classic 90s film."),

            ("The Matrix",              "charlie",  9.5, "Changed cinema forever."),
            ("The Matrix",              "evan",     9.0, "Red pill all the way."),
            ("The Matrix",              "bob",      8.0, "Groundbreaking effects."),

            ("Gladiator",               "alice",    8.5, "Are you not entertained?!"),
            ("Gladiator",               "diana",    8.0, "Epic action sequences."),
            ("Gladiator",               "evan",     7.5, "Good but a bit long."),
        };

        var allMovies = await movieService.GetAllMoviesAsync();

        foreach (var (title, user, score, comment) in seedRatings)
        {
            var movie = allMovies.FirstOrDefault(m => m.Title == title);
            if (movie is null) continue;

            await ratingService.AddRatingAsync(new Rating
            {
                MovieId = movie.Id!,
                UserId = user,
                Score = score,
                Comment = comment
            });
        }

        ConsoleHelper.PrintSuccess($"{seedRatings.Count} ratings added.");
        ConsoleHelper.PrintSuccess("Database seeded successfully!\n");
    }
}
