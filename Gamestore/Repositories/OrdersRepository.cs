using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Repositories;

public class OrdersRepository(DataContext context) : IOrdersRepository
{
    public async Task AddOrderAsync(Order order)
    {
        await context.AddAsync(order);
    }

    public async Task<Order> GetOpenOrderIdByCotumerIdAsync(Guid customerId)
    {
        var order = await context.Orders
            .Where(o => o.CustomerID == customerId & o.Status == OrderStatus.Open)
            .SingleOrDefaultAsync();
        return order;
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId)
    {
        var order = await context.Orders
            .Where(o => o.Id == orderId)
            .Select(o => new OrderResponseDto
            {
                Id = o.Id,
                CustomerId = o.CustomerID,
                Date = o.Date,
            })
            .SingleOrDefaultAsync();
        return order;
    }

    public void DeleteOder(Order order)
    {
        context.Orders.Remove(order);
    }

    public async Task<List<OrderResponseDto>> GetPaidAndCancelledOrder(Guid customerId)
    {
        var orders = await context.Orders
            .Where(o => o.CustomerID == customerId && (o.Status == OrderStatus.Cancelled || o.Status == OrderStatus.Paid))
            .Select(o => new OrderResponseDto
            {
                CustomerId = o.CustomerID,
                Id = o.Id,
                Date = o.Date,
            })
            .ToListAsync();
        return orders;
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersAsync(Guid customerId, Dictionary<string, DateTime> dates)
    {
        var ordersQuery = context.Orders.AsQueryable();

        if (dates.TryGetValue("start", out DateTime value))
        {
            ordersQuery = ordersQuery.Where(o => o.Date >= value && o.CustomerID == customerId);
        }

        if (dates.TryGetValue("end", out DateTime endValue))
        {
            ordersQuery = ordersQuery.Where(o => o.Date <= endValue && o.CustomerID == customerId);
        }

        var orders = await ordersQuery.Select(o => new OrderResponseDto
        {
            CustomerId = o.CustomerID,
            Id = o.Id,
            Date = o.Date,
        }).ToListAsync();

        return orders.IsNullOrEmpty() ? [] : orders;
    }
}
