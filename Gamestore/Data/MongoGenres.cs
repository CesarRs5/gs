using Gamestore.Helpers;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Data;

public class MongoGenres(IMongoClient client)
{
    public const string DataBaseName = "Northwind";
    private readonly IMongoDatabase _database = client.GetDatabase(DataBaseName);

    public async Task<List<Genre>> GetNorthwindGenresAsync()
    {
        var collection = _database.GetCollection<NorthwindGenres>("categories");
        var categories = await collection.Find(_ => true).ToListAsync();
        var genres = EntitiesMapper.CategoriesToGenres(categories);
        return genres;
    }
}
