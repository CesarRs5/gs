using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IOrdersRepository
{
    Task AddOrderAsync(Order order);

    Task<Order> GetOpenOrderIdByCotumerIdAsync(Guid customerId);

    Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId);

    void DeleteOder(Order order);

    Task<List<OrderResponseDto>> GetPaidAndCancelledOrder(Guid customerId);

    Task<List<OrderResponseDto>> GetAllOrdersAsync(Guid customerId, Dictionary<string, DateTime> dates);
}
