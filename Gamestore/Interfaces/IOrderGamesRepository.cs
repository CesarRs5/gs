using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IOrderGamesRepository
{
    Task AddOrderGameAsync(OrderGame orderGame);

    Task<OrderGame> GetOrderByOrderAndGameIdAsync(Guid gameId, Guid orderId);

    Task<OrderGame> UpdateOrderGameAsync(OrderGame orderGame, double price);

    void DeleteOrderGame(OrderGame orderGame);

    Task<List<GameOrderResponseDto>> GetOrderDetailsAsync(Guid orderId);

    Task<List<OrderGame>> IsThereAnyOrderGameAsync(Guid orderId);
}
