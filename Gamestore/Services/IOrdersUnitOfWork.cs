using Gamestore.Interfaces;

namespace Gamestore.Services;

public interface IOrdersUnitOfWork
{
    IOrdersRepository OrdersRepo { get; set; }

    IOrderGamesRepository OrderGamesRepo { get; set; }

    Task SaveChangesAsync();
}
