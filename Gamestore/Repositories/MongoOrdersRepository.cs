using Gamestore.Interfaces;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Repositories;

public class MongoOrdersRepository(IMongoClient client) : IMongoOrdersRepository
{
    public const string DataBaseName = "Northwind";

    private readonly IMongoCollection<MongoOrder> _collection = client.GetDatabase(DataBaseName)
        .GetCollection<MongoOrder>("orders");

    public async Task<List<MongoOrder>> GetAllMongoOrdersAsync()
    {
        var orders = await _collection.Find(_ => true).ToListAsync();
        return orders;
    }
}
