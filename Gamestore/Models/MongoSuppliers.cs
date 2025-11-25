using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Gamestore.Models;

public class MongoSuppliers
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    [BsonElement("SupplierID")]
    public int SupplierID { get; set; }

    [BsonElement("CompanyName")]
    public string? CompanyName { get; set; }

    [BsonElement("ContactName")]
    public string? ContactName { get; set; }

    [BsonElement("ContactTitle")]
    public string? ContactTitle { get; set; }

    [BsonElement("Address")]
    public BsonValue? Address { get; set; }

    [BsonElement("City")]
    public BsonValue? City { get; set; }

    [BsonElement("Region")]
    public BsonValue? Region { get; set; }

    [BsonElement("PostalCode")]
    public BsonValue? PostalCode { get; set; }

    [BsonElement("Country")]
    public BsonValue? Country { get; set; }

    [BsonElement("Phone")]
    public BsonValue? Phone { get; set; }

    [BsonElement("Fax")]
    public BsonValue? Fax { get; set; }

    [BsonElement("HomePage")]
    public string? HomePage { get; set; }

    [BsonElement("field12")]
    public BsonValue? Field12 { get; set; }
}