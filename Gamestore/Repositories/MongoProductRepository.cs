using Gamestore.Interfaces;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Repositories;

public class MongoProductRepository(IMongoClient client) : IMongoProductRepository
{
    public const string DataBaseName = "Northwind";

    private readonly IMongoCollection<MongoProduct> _collection = client.GetDatabase(DataBaseName)
        .GetCollection<MongoProduct>("products");

    public async Task<List<MongoProduct>> GetallProductsAsync()
    {
        var products = await _collection.Find(_ => true).ToListAsync();
        return products;
    }

    public async Task<MongoProduct> GetGameByKeyAsync(string key)
    {
        var product = await _collection.Find(p => p.GameKey == key).FirstOrDefaultAsync();
        return product;
    }

    public async Task IncreaseGameViews(string key)
    {
        var filter = Builders<MongoProduct>.Filter.Eq(p => p.GameKey, key);
        var update = Builders<MongoProduct>.Update.Inc(p => p.ViewsCount, 1);

        await _collection.UpdateManyAsync(filter, update);
    }
}
