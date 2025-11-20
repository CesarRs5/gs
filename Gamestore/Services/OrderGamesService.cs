using System.Net;
using System.Text;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Helpers;
using Gamestore.Models;
using Newtonsoft.Json;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Gamestore.Services;

public class OrderGamesService(
    IMongoUnitOfWork mongoUnitOfWork,
    IUnitOfWork unitOfWork,
    IOrdersUnitOfWork ordersUnitOfWork) : IOrderGamesService
{
    public const int FirstItemAdded = 1;
    public const int MaxAttempts = 10;

    public async Task<Guid> AddGameToCartAsync(string key, Guid customerId)
    {
        var game = await GetGameIdAsync(key);
        IsThisGameSoldOut(game);

        var openedOrder = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId);
        if (openedOrder != null)
        {
            var orderGame = await ordersUnitOfWork.OrderGamesRepo
                .GetOrderByOrderAndGameIdAsync(game.Id, openedOrder.Id);
            if (DoesOrderGameExist(orderGame))
            {
                await ordersUnitOfWork.OrderGamesRepo.UpdateOrderGameAsync(orderGame, game.Price);
            }
            else
            {
                var newOrderGame = CreateOrderGame(game, openedOrder.Id);
                await ordersUnitOfWork.OrderGamesRepo.AddOrderGameAsync(newOrderGame);
            }
        }
        else
        {
            var order = CreateOrder(customerId);
            await ordersUnitOfWork.OrdersRepo.AddOrderAsync(order);
            var orderGame = CreateOrderGame(game, order.Id);
            await ordersUnitOfWork.OrderGamesRepo.AddOrderGameAsync(orderGame);
        }

        game.UnitInStock--;
        await ordersUnitOfWork.SaveChangesAsync();
        return Guid.NewGuid();
    }

    public async Task<List<OrderResponseDto>> GetPaidAndCancelledOrdersAsync(Guid customerId)
    {
        var orders = await ordersUnitOfWork.OrdersRepo.GetPaidAndCancelledOrder(customerId);
        return orders;
    }

    public async Task<OrderResponseDto> GetOrderByIdAsync(Guid orderId)
    {
        var order = await ordersUnitOfWork.OrdersRepo.GetOrderByIdAsync(orderId) ?? throw new NotFoundException("The order you are looking for is not available." +
                "Please check if you entered the correct order id");
        return order;
    }

    public async Task DeleteGameFromCartAsync(string key, Guid customerId)
    {
        var game = await GetGameIdAsync(key);
        var openedOrder = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId) ?? throw new BadRequestException("The game you’re trying to remove isn’t in the order. " +
                "Please double-check and let us know if you need any help!");
        var orderGame = await ordersUnitOfWork.OrderGamesRepo
                .GetOrderByOrderAndGameIdAsync(game.Id, openedOrder.Id);
        if (DoesOrderGameExist(orderGame))
        {
            if (orderGame.Quantity > FirstItemAdded)
            {
                orderGame.Quantity--;
                orderGame.Price = game.Price * orderGame.Quantity;
            }
            else
            {
                ordersUnitOfWork.OrderGamesRepo.DeleteOrderGame(orderGame);
                await DeleteOrderIfThereIsNotOrderGames(openedOrder);
            }

            game.UnitInStock++;
        }

        await ordersUnitOfWork.SaveChangesAsync();
    }

    public async Task<List<GameOrderResponseDto>> GetOrderDetailsAsync(Guid orderId)
    {
        var orderGames = await ordersUnitOfWork.OrderGamesRepo.GetOrderDetailsAsync(orderId);
        return orderGames;
    }

    public async Task<List<GameOrderResponseDto>> GetCartAsync(Guid customerId)
    {
        var openedOrder = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId);
        if (openedOrder == null)
        {
            openedOrder = CreateOrder(customerId);
            await ordersUnitOfWork.OrdersRepo.AddOrderAsync(openedOrder);
            await ordersUnitOfWork.SaveChangesAsync();
        }

        var orderGames = await ordersUnitOfWork.OrderGamesRepo.GetOrderDetailsAsync(openedOrder.Id);
        return orderGames;
    }

    public async Task<BoxTransactionResponseDto> MakeIBoxPayment(PaymentMethodDto method, Guid customerId)
    {
        var url = "http://localhost:5000/api/payments/ibox";
        var order = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId);
        var price = await CalculateOrderPrice(order);
        if (price < 0)
        {
            throw new NotImplementedException();
        }

        var content = PreparePaymentModel(method, 0.0);
        var request = new HttpClient();
        HttpResponseMessage paymentResponse;
        for (var i = 0; i < MaxAttempts; i++)
        {
            paymentResponse = await request.PostAsync(url, content);
            if ((int)paymentResponse.StatusCode == 402)
            {
                await AddGamesBackInStack(order);
                throw new BadRequestException("Payment required");
            }

            if ((int)paymentResponse.StatusCode == 400)
            {
                throw new BadRequestException("Make sure you are entering the right info");
            }
        }

        order.Status = OrderStatus.Paid;
        await ordersUnitOfWork.SaveChangesAsync();
        var response = new BoxTransactionResponseDto
        {
            OrderId = order.Id,
            UserId = customerId,
            PaymentDate = DateTime.Now,
            Sum = price,
        };
        return response;
    }

    public async Task<HttpStatusCode> MakeVisaPayment(PaymentMethodDto method, Guid customerId)
    {
        var url = "http://localhost:5000/api/payments/visa";
        var order = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId);
        var price = await CalculateOrderPrice(order);
        if (price < 0)
        {
            throw new NotImplementedException();
        }

        var content = PreparePaymentModel(method, 0.0);
        var request = new HttpClient();
        HttpResponseMessage paymentResponse = null;
        for (var i = 0; i < MaxAttempts; i++)
        {
            try
            {
                paymentResponse = await request.PostAsync(url, content);
                if ((int)paymentResponse.StatusCode == 415)
                {
                    throw new UnsupportedMediaTypeException("Verify your request type, and try again");
                }

                if ((int)paymentResponse.StatusCode == 402)
                {
                    await AddGamesBackInStack(order);
                    throw new BadRequestException("Payment required");
                }

                if ((int)paymentResponse.StatusCode == 400)
                {
                    throw new BadRequestException("Make sure you are entering the right info");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        order.Status = OrderStatus.Paid;
        await ordersUnitOfWork.SaveChangesAsync();
        return paymentResponse.StatusCode;
    }

    public async Task<byte[]> CreateBankInvoice(Guid customerId)
    {
        var invoice = await CreateInvoicePdf(customerId);
        return invoice;
    }

    public async Task<List<OrderResponseDto>> GetAllOrdersHistory(Guid customerId, OrdersHistoryParamsDto dates)
    {
        var paramsDic = new Dictionary<string, DateTime>();

        if (dates.Start != null)
        {
            var start = DateHelper.ParseWeirdDate(dates.Start) ?? throw new BadRequestException("Invalid Time format.");
            paramsDic.Add("start", start);
        }

        if (dates.End != null)
        {
            var end = DateHelper.ParseWeirdDate(dates.End) ?? throw new BadRequestException("Invalid Time format.");
            paramsDic.Add("end", end);
        }

        var orders = await ordersUnitOfWork.OrdersRepo.GetAllOrdersAsync(customerId, paramsDic);
        var mOrders = await mongoUnitOfWork.MongoOrdersRepo.GetAllMongoOrdersAsync();
        var extraOrders = EntitiesMapper.MongoOrderToOrderResponse(mOrders);
        orders.AddRange(extraOrders);
        var query = orders.AsQueryable();
        if (paramsDic.TryGetValue("start", out DateTime value))
        {
            query = query.Where(o => o.Date >= value);
        }

        if (paramsDic.TryGetValue("end", out DateTime endValue))
        {
            query = query.Where(o => o.Date >= endValue);
        }

        orders = [.. query];
        return orders;
    }

    private async Task AddGamesBackInStack(Order order)
    {
        var orderGames = await GetOrderDetailsAsync(order.Id);
        foreach (var product in orderGames)
        {
            var game = await unitOfWork.GamesRepo.GetGameByIdAsync(product.ProductId);
            game.UnitInStock += product.Quantity;
        }

        order.Status = OrderStatus.Cancelled;
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<byte[]> CreateInvoicePdf(Guid customerId)
    {
        var order = await ordersUnitOfWork.OrdersRepo.GetOpenOrderIdByCotumerIdAsync(customerId);
        var price = await CalculateOrderPrice(order);
        var today = DateTime.Now;
        QuestPDF.Settings.License = LicenseType.Community;
        byte[] bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);

                page.Header().Text("Invoice").FontSize(24).Bold().AlignCenter();

                page.Content().Column(col =>
                {
                    col.Item().Text($"User ID: {customerId}");
                    col.Item().Text($"Order ID: {order.Id}");
                    col.Item().Text($"Creation Date: {today}");
                    col.Item().Text($"Valid Until: {today.AddDays(8)}");
                    col.Item().Text($"Sum: {price}");
                });

                page.Footer().AlignCenter().Text("Thank you for your order!");
            });
        }).GeneratePdf();
        order.Status = OrderStatus.Checkout;
        await ordersUnitOfWork.SaveChangesAsync();
        return bytes;
    }

    private async Task DeleteOrderIfThereIsNotOrderGames(Order openedOrder)
    {
        var orderGames = await ordersUnitOfWork.OrderGamesRepo
            .IsThereAnyOrderGameAsync(openedOrder.Id);
        if (orderGames.Count == 1)
        {
            ordersUnitOfWork.OrdersRepo.DeleteOder(openedOrder);
        }
    }

    private static bool DoesOrderGameExist(OrderGame orderGame)
    {
        return orderGame != null;
    }

    private static void IsThisGameSoldOut(Game game)
    {
        if (game.UnitInStock == 0)
        {
            throw new BadRequestException("El juego solicitado no está disponible en stock.");
        }
    }

    private static Order CreateOrder(Guid customerId)
    {
        var order = new Order
        {
            CustomerID = customerId,
            Id = Guid.NewGuid(),
            Status = OrderStatus.Open,
            Date = DateTime.Now,
        };

        return order;
    }

    private async Task<Game> GetGameIdAsync(string key)
    {
        var game = await unitOfWork.GamesRepo.GetGameByKeyAsync(key)
            ?? throw new NotFoundException($"The game with key '{key}' could not be found. Please verify the game key and try again.");
        return game;
    }

    private static OrderGame CreateOrderGame(Game game, Guid id)
    {
        var orderGame = new OrderGame
        {
            OrderId = id,
            ProductId = game.Id,
            Price = game.Price,
            Quantity = FirstItemAdded,
            Discount = game.Discount,
        };

        return orderGame;
    }

    private async Task<double> CalculateOrderPrice(Order order)
    {
        var orderGames = await ordersUnitOfWork.OrderGamesRepo
            .GetOrderDetailsAsync(order.Id);
        var price = orderGames.Sum(x => x.Price - (x.Discount * x.Quantity)) ?? 0.0;
        return price;
    }

    private static StringContent PreparePaymentModel(PaymentMethodDto method, double price)
    {
        switch (method.Method)
        {
            case "Visa":
                var visaModel = new VisaTransactionRequestDto
                {
                    TransactionAmount = price,
                    CardHolderName = method.Model.Holder,
                    CardNumber = method.Model.CardNumber,
                    ExpirationMonth = method.Model.MonthExpire,
                    Cvv = method.Model.Cvv2,
                    ExpirationYear = method.Model.YearExpire,
                };
                var body = JsonConvert.SerializeObject(visaModel);
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                return content;
            case "IBox terminal":
                var iBoxModel = new BoxTransactionRequestDto
                {
                    TransactionAmount = price,
                    AccountNumber = Guid.NewGuid(),
                    InvoiceNumber = Guid.NewGuid(),
                };
                body = JsonConvert.SerializeObject(iBoxModel);
                content = new StringContent(body, Encoding.UTF8, "application/json");
                return content;
            default:
                throw new BadRequestException("Method not allowed");
        }
    }
}
