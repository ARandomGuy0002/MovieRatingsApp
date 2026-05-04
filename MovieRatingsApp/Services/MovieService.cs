using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MovieRatingsApp.Models;

namespace MovieRatingsApp.Services;
public class MovieService
{
    private readonly IMongoCollection<Movie> _movies;

    public MovieService(IMongoDatabase database)
    {
        _movies = database.GetCollection<Movie>("movies");

        // INDEX: Text index on 'title' for fast search
        var titleIndex = Builders<Movie>.IndexKeys.Text(m => m.Title);
        _movies.Indexes.CreateOne(new CreateIndexModel<Movie>(titleIndex));

        // INDEX: Ascending index on 'genre'
        var genreIndex = Builders<Movie>.IndexKeys.Ascending(m => m.Genre);
        _movies.Indexes.CreateOne(new CreateIndexModel<Movie>(genreIndex));
    }

    // CREATE
    public async Task<Movie> CreateMovieAsync(Movie movie)
    {
        await _movies.InsertOneAsync(movie);
        return movie;
    }

    // READ ALL
    public async Task<List<Movie>> GetAllMoviesAsync()
    {
        return await _movies.Find(_ => true).ToListAsync();
    }

    // READ BY ID
    public async Task<Movie?> GetMovieByIdAsync(string id)
    {
        return await _movies.Find(m => m.Id == id).FirstOrDefaultAsync();
    }

    // READ BY TITLE (uses text index)
    public async Task<List<Movie>> SearchMoviesByTitleAsync(string title)
    {
        var filter = Builders<Movie>.Filter.Regex(m => m.Title,
            new MongoDB.Bson.BsonRegularExpression(title, "i"));
        return await _movies.Find(filter).ToListAsync();
    }

    // UPDATE
    public async Task<bool> UpdateMovieAsync(string id, Movie updatedMovie)
    {
        var update = Builders<Movie>.Update
            .Set(m => m.Title, updatedMovie.Title)
            .Set(m => m.Genre, updatedMovie.Genre)
            .Set(m => m.Year, updatedMovie.Year);

        var result = await _movies.UpdateOneAsync(m => m.Id == id, update);
        return result.ModifiedCount > 0;
    }

    // DELETE
    public async Task<bool> DeleteMovieAsync(string id)
    {
        var result = await _movies.DeleteOneAsync(m => m.Id == id);
        return result.DeletedCount > 0;
    }
}
