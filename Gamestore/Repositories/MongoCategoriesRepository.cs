using Gamestore.Interfaces;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Repositories;

public class MongoCategoriesRepository(IMongoClient client) : IMongoCategoriesRepository
{
    public const string DatabaseName = "Northwind";
    private readonly IMongoCollection<MongoCategory> _collection = client.GetDatabase(DatabaseName)
        .GetCollection<MongoCategory>("categories");

    public async Task<List<MongoCategory>> GetProductCategoryAsync(int categoryId)
    {
        var categories = await _collection.Find(c => c.CategoryID == categoryId)
            .ToListAsync();

        return categories;
    }
}
