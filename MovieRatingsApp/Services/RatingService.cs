using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using MovieRatingsApp.Models;

namespace MovieRatingsApp.Services;
public class RatingService
{
    private readonly IMongoCollection<Rating> _ratings;

    public RatingService(IMongoDatabase database)
    {
        _ratings = database.GetCollection<Rating>("ratings");

        // INDEX: Compound unique index (movieId + userId) - one rating per user per movie
        var compoundIndex = Builders<Rating>.IndexKeys
            .Ascending(r => r.MovieId)
            .Ascending(r => r.UserId);
        var indexOptions = new CreateIndexModel<Rating>(
            compoundIndex,
            new CreateIndexOptions { Unique = true }
        );
        _ratings.Indexes.CreateOne(indexOptions);

        // INDEX: Ascending index on 'movieId' for fast aggregation
        var movieIdIndex = Builders<Rating>.IndexKeys.Ascending(r => r.MovieId);
        _ratings.Indexes.CreateOne(new CreateIndexModel<Rating>(movieIdIndex));
    }

    // CREATE / UPDATE (ако вече е оценявал, обновява)
    public async Task<Rating> AddRatingAsync(Rating rating)
    {
        var filter = Builders<Rating>.Filter.And(
            Builders<Rating>.Filter.Eq(r => r.MovieId, rating.MovieId),
            Builders<Rating>.Filter.Eq(r => r.UserId, rating.UserId)
        );
        var update = Builders<Rating>.Update
            .Set(r => r.Score, rating.Score)
            .Set(r => r.Comment, rating.Comment)
            .Set(r => r.CreatedAt, DateTime.UtcNow)
            .SetOnInsert(r => r.MovieId, rating.MovieId)
            .SetOnInsert(r => r.UserId, rating.UserId);

        var options = new FindOneAndUpdateOptions<Rating>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        return await _ratings.FindOneAndUpdateAsync(filter, update, options)
               ?? rating;
    }

    // READ: Всички рейтинги за филм
    public async Task<List<Rating>> GetRatingsByMovieAsync(string movieId)
    {
        return await _ratings.Find(r => r.MovieId == movieId).ToListAsync();
    }

    // DELETE
    public async Task<bool> DeleteRatingAsync(string id)
    {
        var result = await _ratings.DeleteOneAsync(r => r.Id == id);
        return result.DeletedCount > 0;
    }

    // AGGREGATION: Средна оценка за филм
    public async Task<MovieAverageRating?> GetAverageRatingAsync(string movieId)
    {
        var pipeline = new[]
        {
            new BsonDocument("$match", new BsonDocument("movieId",
                new ObjectId(movieId))),
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$movieId" },
                { "averageScore", new BsonDocument("$avg", "$score") },
                { "totalRatings", new BsonDocument("$sum", 1) }
            })
        };

        return await _ratings
            .Aggregate<MovieAverageRating>(pipeline)
            .FirstOrDefaultAsync();
    }

    // AGGREGATION: Топ N филми по рейтинг
    public async Task<List<MovieAverageRating>> GetTopMoviesAsync(int topN = 5)
    {
        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$movieId" },
                { "averageScore", new BsonDocument("$avg", "$score") },
                { "totalRatings", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$sort", new BsonDocument("averageScore", -1)),
            new BsonDocument("$limit", topN)
        };

        return await _ratings
            .Aggregate<MovieAverageRating>(pipeline)
            .ToListAsync();
    }
}
