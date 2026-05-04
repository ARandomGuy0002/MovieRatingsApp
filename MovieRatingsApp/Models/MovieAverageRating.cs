using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieRatingsApp.Models;
public class MovieAverageRating
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]  // 👈 това оправя грешката
    public string MovieId { get; set; } = string.Empty;

    [BsonElement("averageScore")]
    public double AverageScore { get; set; }

    [BsonElement("totalRatings")]
    public int TotalRatings { get; set; }
}
