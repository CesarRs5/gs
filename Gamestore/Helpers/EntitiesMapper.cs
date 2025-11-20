using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Models;

namespace Gamestore.Helpers;

public static class EntitiesMapper
{
    public static List<Game> MapMongoProducts(List<MongoProduct> products)
    {
        List<Game> games = [];
        foreach (var product in products)
        {
            var game = new Game
            {
                Name = product.ProductName,
                Id = Guid.NewGuid(),
                Key = product.GameKey,
                CreatedAt = DateTime.Now,
                Price = (double)product.UnitPrice,
                UnitInStock = product.UnitsInStock,
                Discount = product.Discontinued,
                ViewsCount = product.ViewsCount,
                PublisherId = Guid.Empty,
            };
            games.Add(game);
        }

        return games;
    }

    public static Game ProductToGame(MongoProduct product)
    {
        var game = new Game
        {
            Name = product.ProductName,
            Id = Guid.NewGuid(),
            Key = product.GameKey,
            CreatedAt = DateTime.Now,
            Price = (double)product.UnitPrice,
            UnitInStock = product.UnitsInStock,
            Discount = product.Discontinued,
            ViewsCount = product.ViewsCount,
            PublisherId = Guid.Empty,
        };

        return game;
    }

    public static List<Genre> CategoriesToGenres(List<NorthwindGenres> categories)
    {
        var genres = categories.Select(g => new Genre
        {
            Id = Guid.NewGuid(),
            Name = g.CategoryName,
        }).ToList();
        return genres;
    }

    public static List<NewGenreDto> CategoriesToGenres(List<MongoCategory> categories)
    {
        List<NewGenreDto> genres = [.. categories.Select(c => new NewGenreDto
        {
            Id = Guid.NewGuid(),
            Name = c.CategoryName ?? throw new BadRequestException("This product does not have any genre"),
        })];

        return genres;
    }

    public static List<Publisher> SuppliersToPublishers(List<MongoSuppliers> suppliers)
    {
        var publishers = suppliers.Select(s => new Publisher
        {
            CompanyName = s.CompanyName ?? throw new BadRequestException("hola"),
            HomePage = s.HomePage,
            Id = Guid.NewGuid(),
        }).ToList();

        return publishers;
    }

    public static GameResponseDto GameToGameResponse(Game game)
    {
        var gameResponse = new GameResponseDto
        {
            Id = game.Id,
            Description = game.Description,
            Key = game.Key,
            Name = game.Name,
            Price = game.Price,
            UnitInStock = game.UnitInStock,
            Discount = game.Discount,
        };
        return gameResponse;
    }

    public static Game UpdateGameRequestToGame(UpdateGameRequestDto request)
    {
        var game = new Game
        {
            CreatedAt = DateTime.UtcNow,
            Id = Guid.NewGuid(),
            Name = request.Game.Name,
            Key = request.Game.Key,
            PublisherId = request.Publisher,
            Price = request.Game.Price,
            UnitInStock = request.Game.UnitInStock,
            Discount = request.Game.Discount,
            ViewsCount = 0,
        };

        return game;
    }

    public static List<OrderResponseDto> MongoOrderToOrderResponse(List<MongoOrder> orders)
    {
        List<OrderResponseDto> newOrder = [];
        foreach (MongoOrder order in orders)
        {
            if (order.OrderDate != null)
            {
                var currentOrder = new OrderResponseDto
                {
                    Id = Guid.NewGuid(),
                    CustomerId = Guid.NewGuid(),
                    Date = Convert.ToDateTime(order.OrderDate),
                };
                newOrder.Add(currentOrder);
            }
        }

        return newOrder;
    }
}
