using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IMongoProductRepository
{
    Task<List<MongoProduct>> GetallProductsAsync();

    Task<MongoProduct> GetGameByKeyAsync(string key);

    Task IncreaseGameViews(string key);
}
