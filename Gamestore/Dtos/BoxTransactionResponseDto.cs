namespace Gamestore.Dtos;

public class BoxTransactionResponseDto
{
    public required Guid UserId { get; set; }

    public required Guid OrderId { get; set; }

    public required DateTime PaymentDate { get; set; }

    public required double Sum { get; set; }
}
