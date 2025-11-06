namespace Gamestore.Dtos;

public class BoxTransactionRequestDto
{
    public required double TransactionAmount { get; set; }

    public required Guid AccountNumber { get; set; }

    public required Guid InvoiceNumber { get; set; }
}
