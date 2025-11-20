using Gamestore.Interfaces;

namespace Gamestore.Services;

public interface IMongoUnitOfWork
{
    IMongoProductRepository MongoProductsRepo { get; set; }

    IMongoSuppliersRepository MongoSuppliersRepo { get; set; }

    IMongoOrdersRepository MongoOrdersRepo { get; set; }

    IMongoCategoriesRepository MongoCategoriesRepo { get; set; }
}
