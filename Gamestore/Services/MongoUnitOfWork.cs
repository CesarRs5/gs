using Gamestore.Interfaces;

namespace Gamestore.Services;

public class MongoUnitOfWork(
    IMongoCategoriesRepository mongoCategoriesRepository,
    IMongoProductRepository mongoRepo,
    IMongoSuppliersRepository mongoSuppliersRepository,
    IMongoOrdersRepository mongoOrdersRepo) : IMongoUnitOfWork
{
    public IMongoProductRepository MongoProductsRepo { get; set; } = mongoRepo;

    public IMongoSuppliersRepository MongoSuppliersRepo { get; set; } = mongoSuppliersRepository;

    public IMongoOrdersRepository MongoOrdersRepo { get; set; } = mongoOrdersRepo;

    public IMongoCategoriesRepository MongoCategoriesRepo { get; set; } = mongoCategoriesRepository;
}
