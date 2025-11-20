using Gamestore.Helpers;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Data;

public class MongoPublishers(IMongoClient client)
{
    private const string DatabaseName = "Northwind";
    private readonly IMongoDatabase _database = client.GetDatabase(DatabaseName);

    public async Task<List<Publisher>> GetMongoSuppliers()
    {
        List<MongoSuppliers> suppliers;
        try
        {
            var suppliersCollection = _database.GetCollection<MongoSuppliers>("suppliers");
            suppliers = await suppliersCollection.Find(_ => true).ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        var publishers = EntitiesMapper.SuppliersToPublishers(suppliers);
        return publishers;
    }
}
