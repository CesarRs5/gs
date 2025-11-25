using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Gamestore.Models;

public class NorthwindGenres
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public required ObjectId Id { get; set; }

    [BsonElement]
    public required int CategoryID { get; set; }

    public required string CategoryName { get; set; }

    public string? Description { get; set; }

    public string? Picture { get; set; }

    [BsonElement("field4")]
    public string? Field4 { get; set; }
}
