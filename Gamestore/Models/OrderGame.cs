namespace Gamestore.Models;

public class OrderGame
{
    public required Guid OrderId { get; set; }

    public required Guid ProductId { get; set; }

    public required double Price { get; set; }

    public required int Quantity { get; set; }

    public int? Discount { get; set; }

    // Navigation property
    public Order? Order { get; set; }

    public Game? Game { get; set; }
}