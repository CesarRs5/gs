using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IMongoOrdersRepository
{
    Task<List<MongoOrder>> GetAllMongoOrdersAsync();
}
