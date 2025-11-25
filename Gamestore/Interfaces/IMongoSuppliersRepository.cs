namespace Gamestore.Interfaces;

public interface IMongoSuppliersRepository
{
    Task<string> GetSupplierById(int supplierId);
}
