using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Repositories;

public class MongoSuppliersRepository(IMongoClient client) : IMongoSuppliersRepository
{
    public const string DataBaseName = "Northwind";

    private readonly IMongoCollection<MongoSuppliers> _collection = client.GetDatabase(DataBaseName)
        .GetCollection<MongoSuppliers>("suppliers");

    public async Task<string> GetSupplierById(int supplierId)
    {
        var supplier = await _collection.Find(s => s.SupplierID == supplierId).SingleOrDefaultAsync()
            ?? throw new BadRequestException("Supplier not found");

        return supplier.CompanyName;
    }
}
