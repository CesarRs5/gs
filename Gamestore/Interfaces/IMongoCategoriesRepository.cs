using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IMongoCategoriesRepository
{
    Task<List<MongoCategory>> GetProductCategoryAsync(int categoryId);
}
