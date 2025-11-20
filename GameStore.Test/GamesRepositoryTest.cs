using AutoMapper;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Repositories;
using GameStore.Test.MockData;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Test;

public class GamesRepositoryTest
{
    [Fact]
    public async Task ShouldReturnTrueIfGameExist()
    {
        var gameName = "Game 1";
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Game, Game>();
        });
        var games = MockGameData.GetMockGames()
            .Select(game => new Game
            {
                Id = game.Id,
                Name = game.Name,
                Key = game.Key,
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
                PublisherId = Guid.NewGuid(),
                ViewsCount = 1,
                CreatedAt = DateTime.Now,
            }
            ).ToList();
        await context.Games.AddRangeAsync(games);
        await context.SaveChangesAsync();
        var mapper = config.CreateMapper();
        var gamesRepo = new GamesRepository(context, mapper);
        var result = await gamesRepo.GameExistsAsync(gameName);

        Assert.True(result);
    }

    [Fact]
    public async Task ShouldReturnAListOfGameObjects()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Game, GameResponseDto>();
        });
        var games = MockGameData.GetMockGames()
            .Select(game => new Game
            {
                Id = game.Id,
                Name = game.Name,
                Key = game.Key,
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
                PublisherId = Guid.NewGuid(),
                ViewsCount = 1,
                CreatedAt = DateTime.Now,
            }
            ).ToList();
        await context.Games.AddRangeAsync(games);
        await context.SaveChangesAsync();
        var mapper = config.CreateMapper();
        var gamesRepo = new GamesRepository(context, mapper);
        var result = await gamesRepo.GetAllGames();

        Assert.NotNull(result);
        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task ShouldReturnAGameObjectByItsId()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Game, GameResponseDto>();
        });
        var games = MockGameData.GetMockGames()
            .Select(game => new Game
            {
                Id = game.Id,
                Name = game.Name,
                Key = game.Key,
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
                PublisherId = Guid.NewGuid(),
                ViewsCount = 1,
                CreatedAt = DateTime.Now,
            }
            ).ToList();
        await context.Games.AddRangeAsync(games);
        await context.SaveChangesAsync();
        var gameId = Guid.Parse("d0b38ade-8b2b-4b4e-b948-3d5d4c5e0131");
        var mapper = config.CreateMapper();
        var gamesRepo = new GamesRepository(context, mapper);
        var result = await gamesRepo.GetGameByIdAsync(gameId);

        Assert.NotNull(result);
        Assert.Equal(gameId, result.Id);
    }

    [Fact]
    public async Task ShouldReturnAGameObjectByItsKey()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Game, GameResponseDto>();
        });
        var games = MockGameData.GetMockGames()
            .Select(game => new Game
            {
                Id = game.Id,
                Name = game.Name,
                Key = game.Key,
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
                PublisherId = Guid.NewGuid(),
                ViewsCount = 1,
                CreatedAt = DateTime.Now,
            }
            ).ToList();
        await context.Games.AddRangeAsync(games);
        await context.SaveChangesAsync();
        var gameKey = "G1-KEY";
        var mapper = config.CreateMapper();
        var gamesRepo = new GamesRepository(context, mapper);
        var result = await gamesRepo.GetGameByKeyAsync(gameKey);

        Assert.NotNull(result);
        Assert.Equal(gameKey, result.Key);
    }

    [Fact]
    public async Task ShouldReturnAnUpdatedGameObject()
    {
        var context = SetupDataContext();
        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Game, GameResponseDto>();
        });
        var games = MockGameData.GetMockGames()
            .Select(game => new Game
            {
                Id = game.Id,
                Name = game.Name,
                Key = game.Key,
                Price = game.Price,
                UnitInStock = game.UnitInStock,
                Discount = game.Discount,
                PublisherId = Guid.NewGuid(),
                ViewsCount = 1,
                CreatedAt = DateTime.Now,
            }
            ).ToList();
        await context.Games.AddRangeAsync(games);
        await context.SaveChangesAsync();
        var mapper = config.CreateMapper();
        var gamesRepo = new GamesRepository(context, mapper);
        var updateGameRequest = new UpdateGameRequestDto
        {
            Game = new GameUpdateDto
            {
                Id = Guid.Parse("d0b38ade-8b2b-4b4e-b948-3d5d4c5e0131"),
                Name = "New Super Cool Game",
                Key = "new-cool-game-key",
                Description = "This is an updated description for the game.",
                Price = 10,
                UnitInStock = 10,
                Discount = 10,
            },
            Genres = [],
            Platforms = []
        };

        var result = await gamesRepo.UpdateGameAsync(updateGameRequest);

        Assert.NotNull(result);
        Assert.IsType<Game>(result);
        Assert.Equal(updateGameRequest.Game.Id, result.Id);
    }
    private static DataContext SetupDataContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString());
        return new DataContext(optionsBuilder.Options);
    }
}
