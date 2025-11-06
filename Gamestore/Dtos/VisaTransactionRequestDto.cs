namespace Gamestore.Dtos;

public class VisaTransactionRequestDto
{
    public required double TransactionAmount { get; set; }

    public required string CardHolderName { get; set; }

    public required string CardNumber { get; set; }

    public required int ExpirationMonth { get; set; }

    public required int Cvv { get; set; }

    public required int ExpirationYear { get; set; }
}
