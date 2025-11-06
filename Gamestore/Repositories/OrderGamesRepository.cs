using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class OrderGamesRepository(DataContext context) : IOrderGamesRepository
{
    public async Task AddOrderGameAsync(OrderGame orderGame)
    {
        await context.OrderGames.AddAsync(orderGame);
    }

    public async Task<OrderGame> GetOrderByOrderAndGameIdAsync(Guid gameId, Guid orderId)
    {
        var gameOrder = await context.OrderGames
            .SingleOrDefaultAsync(og =>
            og.ProductId == gameId & og.OrderId == orderId);
        return gameOrder;
    }

    public async Task<OrderGame> UpdateOrderGameAsync(OrderGame orderGame, double price)
    {
        var updatedOrderGame = await context.OrderGames
            .FirstOrDefaultAsync(og =>
            og.ProductId == orderGame.ProductId & og.OrderId == orderGame.OrderId);

        if (updatedOrderGame != null)
        {
            updatedOrderGame.Quantity++;
            updatedOrderGame.Price = price * updatedOrderGame.Quantity;
        }

        return updatedOrderGame;
    }

    public void DeleteOrderGame(OrderGame orderGame)
    {
        context.OrderGames.Remove(orderGame);
    }

    public async Task<List<GameOrderResponseDto>> GetOrderDetailsAsync(Guid orderId)
    {
        var orderGames = await context.OrderGames
            .Where(og => og.OrderId == orderId)
            .Select(og => new GameOrderResponseDto
            {
                ProductId = og.ProductId,
                Price = og.Price,
                Quantity = og.Quantity,
                Discount = og.Discount,
            })
            .ToListAsync();
        return orderGames;
    }

    public async Task<List<OrderGame>> IsThereAnyOrderGameAsync(Guid orderId)
    {
        var orders = await context.OrderGames
            .Where(og => og.OrderId == orderId)
            .ToListAsync();
        return orders;
    }
}
