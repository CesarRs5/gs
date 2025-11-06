namespace Gamestore.Dtos;

public class GameOrderResponseDto
{
    public required Guid ProductId { get; set; }

    public required double Price { get; set; }

    public required int Quantity { get; set; }

    public int? Discount { get; set; }
}
