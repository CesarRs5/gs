using Gamestore.Controllers;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Models;
using Gamestore.Services;
using GameStore.Test.MockData;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.ComponentModel.DataAnnotations;


namespace GameStore.Test;

public class GamesControllerTest
{
    [Fact]
    public async Task ShouldReturnAllGames()
    {
        // Arrange
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(n => n.GetAllGamesAsync(MockFilterRequest.GetFilterParams()))
            .ReturnsAsync(MockPagedGamesResponse.GetPagedGames());
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        var games = await controller.GetAllGamesAsync(MockFilterRequest.GetFilterParams());

        Assert.NotNull(games);
        var result = Assert.IsType<OkObjectResult>(games.Result);
        var response = Assert.IsType<List<GameResponseDto>>(result.Value);
        Assert.Equal(4, response.Count);
    }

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

        var expectedResponse = new Game
        {
            Id = Guid.NewGuid(),
            Key = newGameRequest.Game.Key,
            Name = newGameRequest.Game.Name,
            Description = newGameRequest.Game.Description,
            Price = newGameRequest.Game.Price,
            UnitInStock = newGameRequest.Game.UnitInStock,
            Discount = newGameRequest.Game.Discount,
            PublisherId = Guid.NewGuid(),
            CreatedAt = DateTime.Now,
            ViewsCount = 1,
        };

        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(n => n.AddNewGameAsync(newGameRequest))
            .ReturnsAsync(expectedResponse);
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        var result = await controller.AddNewGameAsync(newGameRequest);

        Assert.NotNull(result);
        Assert.IsType<ActionResult<Game>>(result);
        Assert.Equal(expectedResponse.Id, result.Value.Id);
    }

    [Fact]
    public async Task ShouldThrowABadRequestAtAddNewGame()
    {
        var newInvalidGameRequest = new NewGameRequest
        {
            Game = new GameDto
            {
                Name = "",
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

        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(n => n.AddNewGameAsync(newInvalidGameRequest));


        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);
        var result = await Assert.ThrowsAsync<BadRequestException>(async () =>
            await controller.AddNewGameAsync(newInvalidGameRequest)
            );
        Assert.IsType<string>(result.Message);

    }

    [Fact]
    public async Task ShouldReturnGameByItsId()
    {
        //Arrange

        var wrongId = Guid.NewGuid();
        var gameResponse = new GameResponseDto
        {
            Id = Guid.NewGuid(),
            Description = "game test",
            Name = "Test game",
            Key = "lkfflkf",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
        };
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(g => g.GetGameById(gameResponse.Id))
            .ReturnsAsync(gameResponse);
        var gameController = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await gameController.GetGameByIdAsync(gameResponse.Id);

        //assert 
        Assert.NotNull(result);

        var objectResult = Assert.IsType<OkObjectResult>(result.Result);
        var game = Assert.IsType<GameResponseDto>(objectResult.Value);
        Assert.True(game.Id == gameResponse.Id);
        Assert.True(wrongId != gameResponse.Id);
    }

    [Fact]
    public async Task ShouldReturnGameByItsKey()
    {
        //Arrange
        var wrongKey = "Wrong gameKey";
        var gameResponse = new GameResponseDto
        {
            Id = Guid.NewGuid(),
            Description = "game test",
            Name = "Test game",
            Key = "lkfflkf",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
        };
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(g => g.GetGameBykey(gameResponse.Key))
            .ReturnsAsync(gameResponse);
        var gameController = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await gameController.GetGameByKeyAsync(gameResponse.Key);

        //assert 
        Assert.NotNull(result);

        var objectResult = Assert.IsType<OkObjectResult>(result.Result);
        var game = Assert.IsType<GameResponseDto>(objectResult.Value);
        Assert.True(game.Key == gameResponse.Key);
        Assert.True(wrongKey != gameResponse.Key);
    }

    [Fact]
    public void ShouldReturnNonContent()
    {
        //arrange
        var genreId = Guid.NewGuid();
        var platformId = Guid.NewGuid();
        var gameId = Guid.NewGuid();

        var gameToUpdate = new GameUpdateDto
        {
            Name = "Test",
            Key = "TestKey",
            Description = "TestDescription",
            Id = gameId,
            Price = 10,
            Discount = 1,
            UnitInStock = 1,

        };

        var updateRequest = new UpdateGameRequestDto
        {
            Game = gameToUpdate,
            Genres = [
                    genreId,
                ],
            Platforms = [
                    platformId,
                ],
        };

        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(u => u.UpdateGameAsync(updateRequest));
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //act
        var result = Assert.ThrowsAsync<Exception>(async () =>
            await controller.UpdateGameAsync(updateRequest)
        );
        Assert.IsType<AggregateException>(result.Exception);
    }

    [Fact]
    public async Task ShouldDeleteAGameAndReturnNoContent()
    {
        //Arrange

        var gameResponse = new GameResponseDto
        {
            Id = Guid.NewGuid(),
            Description = "game test",
            Name = "Test game",
            Key = "lkfflkf",
            Price = 10,
            UnitInStock = 1,
            Discount = 1,
        };

        var gameKey = "gameKey";
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(d => d.DeleteGameAsync(gameKey)).
            Returns(Task.CompletedTask);
        mockGameService.Setup(service => service.GetGameBykey(gameKey))
       .ReturnsAsync(gameResponse);
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await controller.DeleteGameByKeyAsync(gameKey);

        //Assert
        Assert.NotNull(result);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task ShouldReturnAValidationException()
    {
        //Arrange
        var gameKey = "gameKey";
        var wrongGameKey = "wrongGameKey";
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(d => d.DeleteGameAsync(gameKey)).
            ThrowsAsync(new ValidationException("This game does not exist"));
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await controller.DeleteGameByKeyAsync(wrongGameKey);

        // Assert
        Assert.NotNull(result);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task ShouldReturnAStringSayingDownloading()
    {
        //arrange
        var gameKey = "gameKey1";
        var fakePath = "C:\\Users\\CesarReynoso\\source\\repos" +
            "\\game-store-v2-with-branches\\Gamestore\\GameFiles\\gameKey1.txt";
        var mockGameService = new Mock<IGameService>();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(d => d.DownloadGame(gameKey)).
            ReturnsAsync(fakePath);
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act 
        var result = await Assert.ThrowsAnyAsync<ConflictException>(async () =>
             await controller.DownloadGameAsync(gameKey)
        );

        Assert.IsType<ConflictException>(result);
        Assert.IsType<string>(result.Message);
    }

    [Fact]
    public async Task ShouldReturnListOfGenresWithGameKey()
    {
        //Arrange
        var gameKey = "gameTestKey";
        var genres = MockNewGenreDto.GetMockGenres();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockGameService = new Mock<IGameService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(g => g.GetGenresByGameKey(gameKey)).ReturnsAsync(genres);
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await controller.GetGenresByGameKeyAsync(gameKey);

        //Assert
        Assert.NotNull(result);
        var objectResult = Assert.IsType<OkObjectResult>(result.Result);
        var genreList = Assert.IsType<List<NewGenreDto>>(objectResult.Value);
        Assert.Equal(6, genreList.Count);
    }

    [Fact]
    public async Task ShouldReturnListOfPlatformsWithGameKey()
    {
        //Arrange
        var gameKey = "gameTestKey";
        var platforms = MockPlatformData.GetMockPlatforms();
        var mockOrderGamesService = new Mock<IOrderGamesService>();
        var mockGameService = new Mock<IGameService>();
        var mockIGameCommentsService = new Mock<IGameCommentsService>();
        mockGameService.Setup(g => g.GetPlatformsByGameKey(gameKey)).ReturnsAsync(platforms);
        var controller = new GamesController(
            mockGameService.Object,
            mockOrderGamesService.Object,
            mockIGameCommentsService.Object);

        //Act
        var result = await controller.GetPlatformByGameKeyAsync(gameKey);

        //Assert
        Assert.NotNull(result);
        var objectResult = Assert.IsType<OkObjectResult>(result.Result);
        var genreList = Assert.IsType<List<PlatformDto>>(objectResult.Value);
        Assert.Equal(5, genreList.Count);
    }

}