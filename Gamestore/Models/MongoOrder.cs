using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Gamestore.Models;

public class MongoOrder
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; }

    public int? OrderID { get; set; }

    public string? CustomerID { get; set; }

    public int? EmployeeID { get; set; }

    public string? OrderDate { get; set; }

    public string? RequiredDate { get; set; }

    public string? ShippedDate { get; set; }

    public int? ShipVia { get; set; }

    public double? Freight { get; set; }

    public string? ShipName { get; set; }

    public BsonValue? ShipAddress { get; set; }

    public BsonValue? ShipCity { get; set; }

    public BsonValue? ShipRegion { get; set; }

    public BsonValue? ShipPostalCode { get; set; }

    public BsonValue? ShipCountry { get; set; }

    [BsonElement("field14")]
    public string? Field14 { get; set; }
}
