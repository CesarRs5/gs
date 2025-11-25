using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController(IOrderGamesService orderGamesService) : ControllerBase
{
    [HttpDelete("cart/{key}")]
    public async Task<ActionResult> DeleteGameFromCartAsync(string key)
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        await orderGamesService.DeleteGameFromCartAsync(key, customerId);
        return NoContent();
    }

    [HttpGet]
    public async Task<List<OrderResponseDto>> GetPaidAndCancelledOrdersAsync()
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        var orders = await orderGamesService.GetPaidAndCancelledOrdersAsync(customerId);
        return orders;
    }

    [HttpGet("{id}")]
    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid id)
    {
        var order = await orderGamesService.GetOrderByIdAsync(id);
        return order;
    }

    [HttpGet("{id}/details")]
    public async Task<List<GameOrderResponseDto>> GetOrderDetailsAsync(Guid id)
    {
        var details = await orderGamesService.GetOrderDetailsAsync(id);
        return details;
    }

    [HttpGet("cart")]
    public async Task<List<GameOrderResponseDto>> GetCartAsync()
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        var cart = await orderGamesService.GetCartAsync(customerId);
        return cart;
    }

    [HttpGet("payment-methods")]
    public ActionResult GetPaymentMethods()
    {
        var paymentMethods = new PaymentMethodResponse
        {
            PaymentMethods =
            [
                new()
                {
                    ImageUrl = "https://as1.ftcdn.net/jpg/01/98/24/94/1000_F_198249439_yFuR99tdzoyocZPktmdG5lD8b0mPL6W9.jpg",
                    Title = "Bank",
                    Description = "Pago desde banco",
                },
                new()
                {
                    ImageUrl = "https://a0.anyrgb.com/pngimg/990/1580/ibox-new-payment-terminal-privatbank-rates-chernihiv-selfservice-ukraine-value-cash.png",
                    Title = "IBox terminal",
                    Description = "Pago con IBox terminal",
                },
                new()
                {
                    ImageUrl = "https://1000marcas.net/wp-content/uploads/2019/12/VISA-Logo-500x281.png",
                    Title = "Visa",
                    Description = "Pago con tarjeta de crédito Visa",
                },
            ],
        };
        return Ok(paymentMethods);
    }

    [HttpPost("payment")]
    public async Task<ActionResult> MakePayment(PaymentMethodDto method)
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        switch (method.Method)
        {
            case "Bank":
                var result = await orderGamesService.CreateBankInvoice(customerId);
                return File(result, "application/pdf", "invoice.pdf");

            case "IBox terminal":
                var iBoxResult = await orderGamesService.MakeIBoxPayment(method, customerId);
                return Ok(iBoxResult);

            case "Visa":
                var visaResult = await orderGamesService.MakeVisaPayment(method, customerId);
                return Ok(visaResult);

            default:
                return BadRequest("Method not allowed");
        }
    }

    [HttpGet("history")]
    public async Task<List<OrderResponseDto>> GetOrdersHistoryAsync([FromHeader] OrdersHistoryParamsDto dates)
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        var orders = await orderGamesService.GetAllOrdersHistory(customerId, dates);
        return orders;
    }
}
