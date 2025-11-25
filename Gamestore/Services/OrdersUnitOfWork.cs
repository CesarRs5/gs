using Gamestore.Data;
using Gamestore.Interfaces;

namespace Gamestore.Services;

public class OrdersUnitOfWork(
    DataContext context,
    IOrderGamesRepository orderGamesRepository,
    IOrdersRepository ordersRepository) : IOrdersUnitOfWork
{
    public IOrdersRepository OrdersRepo { get; set; } = ordersRepository;

    public IOrderGamesRepository OrderGamesRepo { get; set; } = orderGamesRepository;

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
