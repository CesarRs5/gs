namespace Gamestore.Dtos;

public class PaymentModel
{
    public required string Holder { get; set; }

    public required string CardNumber { get; set; }

    public required int MonthExpire { get; set; }

    public required int YearExpire { get; set; }

    public required int Cvv2 { get; set; }
}