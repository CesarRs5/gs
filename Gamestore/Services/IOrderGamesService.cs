using System.Net;
using Gamestore.Dtos;

namespace Gamestore.Services;

public interface IOrderGamesService
{
    Task<Guid> AddGameToCartAsync(string key, Guid customerId);

    Task<List<OrderResponseDto>> GetPaidAndCancelledOrdersAsync(Guid customerId);

    Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId);

    Task DeleteGameFromCartAsync(string key, Guid customerId);

    Task<List<GameOrderResponseDto>> GetOrderDetailsAsync(Guid orderId);

    Task<List<GameOrderResponseDto>> GetCartAsync(Guid customerId);

    Task<BoxTransactionResponseDto> MakeIBoxPayment(PaymentMethodDto method, Guid customerId);

    Task<HttpStatusCode> MakeVisaPayment(PaymentMethodDto method, Guid customerId);

    Task<byte[]> CreateBankInvoice(Guid customerId);

    Task<List<OrderResponseDto>> GetAllOrdersHistory(Guid customerId, OrdersHistoryParamsDto dates);
}
