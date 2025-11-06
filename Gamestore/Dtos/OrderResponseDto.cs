namespace Gamestore.Dtos;

public class OrderResponseDto
{
    public required Guid Id { get; set; }

    public required Guid CustomerId { get; set; }

    public required DateTime? Date { get; set; }
}
