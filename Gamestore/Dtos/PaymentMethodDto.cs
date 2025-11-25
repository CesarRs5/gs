namespace Gamestore.Dtos;

public class PaymentMethodDto
{
    public required string Method { get; set; }

    public PaymentModel? Model { get; set; }
}
