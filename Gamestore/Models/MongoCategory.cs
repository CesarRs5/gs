using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Gamestore.Models;

public class MongoCategory
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    public int? CategoryID { get; set; }

    public string? CategoryName { get; set; }

    public string? Description { get; set; }

    public string? Picture { get; set; }

    [BsonElement("field4")]
    public string? Field4 { get; set; }
}
