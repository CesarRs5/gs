namespace Gamestore.Models;

public class Order
{
    public required Guid Id { get; set; }

    public DateTime? Date { get; set; }

    public required Guid CustomerID { get; set; }

    public required OrderStatus Status { get; set; }

    // Navigation property
    public List<OrderGame>? OrderGames { get; set; } = [];
}
