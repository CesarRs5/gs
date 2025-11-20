using Gamestore.Dtos;
using Gamestore.Models;
using Gamestore.Services;
using GameStore.Test.MockData;
using Moq;

namespace GameStore.Test;

public class GameServiceTest
{
    [Fact]
    public async Task ShouldReturnANewGame()
    {
        var newGameRequest = new NewGameRequest
        {
            Game = new GameDto
            {
                Name = "New Exciting Game",
                Description = "An amazing description for the game!",
                Key = "NEW-GAME-KEY",
                Price = 10,
                UnitInStock = 1,
                Discount = 1,
            },
            Genres =
            [
                Guid.NewGuid(), // Simula el primer género
                Guid.NewGuid()  // Simula el segundo género
            ],
            Platforms =
            [
                Guid.NewGuid(), // Simula la primera plataforma
                Guid.NewGuid()  // Simula la segunda plataforma
            ]
        };

        var newGame = new Game
        {
            Id = Guid.NewGuid(),
            Key = newGameRequest.Game.Key,
            Name = newGameRequest.Game.Name,
            Description = newGameRequest.Game.Description,
            Price = newGameRequest.Game.Price,
            UnitInStock = newGameRequest.Game.UnitInStock,
            Discount = newGameRequest.Game.Discount,
            PublisherId = newGameRequest.Publisher,
            CreatedAt = DateTime.Now,
            ViewsCount = 2,

        };

        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();

        mockUnitOfWork.Setup(u => u.GamesRepo.AddGameAsync(newGame));
        mockUnitOfWork.Setup(u => u.GameGenresRepo.
            AddGameGenreAsync(MockGameGenreData.GetMockGameGenres()));
        mockUnitOfWork.Setup(u => u.GamePlatformsRepo.
            AddGamePlatformAsync(MockGamePlatformData.GetMockGamePlatforms()));
        mockUnitOfWork.Setup(u => u.SaveChangesAsync());
        mockGameGenresService.Setup(gg => gg.
            RequestToGameGenres(newGameRequest.Genres, newGame.Id))
            .ReturnsAsync(MockGameGenreData.GetMockGameGenres());
        mockGamePlatformsService.Setup(gp => gp.
            RequestToGamePlatforms(newGameRequest.Platforms, newGame.Id))
            .ReturnsAsync(MockGamePlatformData.GetMockGamePlatforms());
        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object
            );
        //Act
        var result = await gameService.AddNewGameAsync(newGameRequest);

        //Assert
        Assert.NotNull(result);
        Assert.IsType<Game>(result);
    }

    [Fact]
    public async Task ShouldReturnAGameResponseDtoByKeyGame()
    {
        var gameKey = "gameKey";
        var game = new Game
        {
            Id = Guid.NewGuid(),
            Key = gameKey,
            Name = "gameName",
            Description = "gameDescription",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 2,
        };
        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();

        mockUnitOfWork.Setup(gr => gr.GamesRepo.GetGameByKeyAsync(gameKey))
            .ReturnsAsync(game);
        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);

        //Act
        var result = await gameService.GetGameBykey(gameKey);

        Assert.NotNull(result);
        Assert.IsType<GameResponseDto>(result);
        Assert.Equal(gameKey, result.Key);
    }

    [Fact]
    public async Task ShouldReturnAGameResponseDtoByGameId()
    {
        var game = new Game
        {
            Id = Guid.NewGuid(),
            Key = "gameKey",
            Name = "gameName",
            Description = "gameDescription",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 2,
        };
        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();

        mockUnitOfWork.Setup(gr => gr.GamesRepo.GetGameByIdAsync(game.Id))
            .ReturnsAsync(game);
        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);

        //Act
        var result = await gameService.GetGameById(game.Id);

        Assert.NotNull(result);
        Assert.IsType<GameResponseDto>(result);
        Assert.Equal(game.Id, result.Id);
    }

    [Fact]
    public async Task ShouldReturnAGameUpdated()
    {
        var gameUpdate = new GameUpdateDto
        {
            Id = Guid.NewGuid(),
            Name = "Example Game",
            Key = "example-key",
            Description = "This is an example game.",
            Price = 10,
            Discount = 1,
            UnitInStock = 1,
        };

        var updateGameRequest = new UpdateGameRequestDto
        {
            Game = gameUpdate,
            Genres =
        [
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid()
        ],
            Platforms =
        [
            Guid.NewGuid(),
            Guid.NewGuid()
        ]
        };

        var game = new Game
        {
            Id = gameUpdate.Id,
            Key = "gameKey",
            Name = "gameName",
            Description = "gameDescription",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 2,
        };
        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();
        mockUnitOfWork.Setup(gr => gr.GamesRepo.UpdateGameAsync(updateGameRequest))
            .ReturnsAsync(game);
        mockUnitOfWork.Setup(u => u.GameGenresRepo
            .AddGameGenreAsync(MockGameGenreData.GetMockGameGenres()));
        mockUnitOfWork.Setup(u => u.GamePlatformsRepo
            .AddGamePlatformAsync(MockGamePlatformData.GetMockGamePlatforms()));
        mockUnitOfWork.Setup(u => u.SaveChangesAsync());
        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);

        var result = await gameService.UpdateGameAsync(updateGameRequest);

        Assert.NotNull(result);
        Assert.IsType<Game>(result);
        Assert.Equal(game.Id, result.Id);
    }

    [Fact]
    public async Task ShouldReturnAllGames()
    {
        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();
        mockUnitOfWork.Setup(g => g.GamesRepo.GetAllGames())
            .ReturnsAsync(MockGameData.GetMockGames());
        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);
        var result = await gameService.GetAllGamesAsync(MockFilterRequest.GetFilterParams());

        Assert.NotNull(result);
        Assert.IsType<GameResponseDto>(result);
        Assert.Equal(4, result.Games.Count);
    }

    [Fact]
    public async Task ShouldReturnAllGenresByGameKey()
    {
        var genres = new List<NewGenreDto>
            {
                new() { Id = Guid.NewGuid(), Name = "Action", ParentGenreId = null },
                new() { Id = Guid.NewGuid(), Name = "Adventure", ParentGenreId = null }
            };
        var gameKey = "gameKey";
        var genreIds = MockGameGenreData.GetMockGameGenres()
            .Select(g => g.GenreId).ToList();
        var gameId = MockGameGenreData.GetMockGameGenres()[0].GameId;
        var game = new Game
        {
            Id = gameId,
            Name = "gameName",
            Description = "Desc",
            Key = gameKey,
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 2,
        };

        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();
        mockUnitOfWork.Setup(gr => gr.GamesRepo.GetGameByKeyAsync(gameKey))
            .ReturnsAsync(game);
        mockGameGenresService.Setup(gg => gg.GetGameGenresByGameId(game.Id))
            .ReturnsAsync(MockGameGenreData.GetMockGameGenres());
        mockGameGenresService.Setup(gg => gg.GetGenresByIds(genreIds))
            .ReturnsAsync(genres);

        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);

        var result = await gameService.GetGenresByGameKey(gameKey);


        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.IsType<List<NewGenreDto>>(result);
    }

    [Fact]
    public async Task ShouldReturnAllPlatformsByGameKey()
    {
        var platforms = new List<PlatformDto>
            {
                new() { Id = Guid.NewGuid(), Type = "Android" },
                new() { Id = Guid.NewGuid(), Type = "Xbox"}
            };
        var gameKey = "gameKey";
        var genreIds = MockGamePlatformData.GetMockGamePlatforms()
            .Select(g => g.PlatformId).ToList();
        var gameId = MockGamePlatformData.GetMockGamePlatforms()[0].GameId;
        var game = new Game
        {
            Id = gameId,
            Name = "gameName",
            Description = "Desc",
            Key = gameKey,
            Price = 10,
            UnitInStock = 3,
            Discount = 0,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 2,
        };

        var mockMongoUnitOfWork = new Mock<IMongoUnitOfWork>();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockGameGenresService = new Mock<IGameGenresService>();
        var mockGamePlatformsService = new Mock<IGamePlatformsService>();
        mockUnitOfWork.Setup(gr => gr.GamesRepo.GetGameByKeyAsync(gameKey))
            .ReturnsAsync(game);
        mockGamePlatformsService.Setup(gg => gg.GetGamePlatformsByGameId(game.Id))
            .ReturnsAsync(MockGamePlatformData.GetMockGamePlatforms());
        mockGamePlatformsService.Setup(gg => gg.GetPlatformsByIds(genreIds))
            .ReturnsAsync(platforms);

        var gameService = new GameService(
            mockMongoUnitOfWork.Object,
            mockUnitOfWork.Object,
            mockGameGenresService.Object,
            mockGamePlatformsService.Object);

        var result = await gameService.GetPlatformsByGameKey(gameKey);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.IsType<List<PlatformDto>>(result);
    }
}
