using System.Text.Json;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Extension;
using Gamestore.Helpers;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace Gamestore.Services;

public class GameService(
    IMongoUnitOfWork mongoUnitOfWork,
    IUnitOfWork unitOfWork,
    IGameGenresService gameGenresService,
    IGamePlatformsService gamePlatformsService) : IGameService
{
    public async Task<Game> AddNewGameAsync(NewGameRequest game)
    {
        var gameGuid = Guid.NewGuid();
        var newGame = await RequestToGame(game, gameGuid);
        await unitOfWork.GamesRepo.AddGameAsync(newGame);
        if (game.Genres.Count > 0)
        {
            var gameGenres = await gameGenresService
                .RequestToGameGenres(game.Genres, gameGuid);
            await unitOfWork.GameGenresRepo.AddGameGenreAsync(gameGenres);
        }

        if (game.Platforms.Count > 0)
        {
            var gamePlatforms = await gamePlatformsService
                .RequestToGamePlatforms(game.Platforms, gameGuid);
            await unitOfWork.GamePlatformsRepo.AddGamePlatformAsync(gamePlatforms);
        }

        await unitOfWork.SaveChangesAsync();
        return newGame;
    }

    public async Task<GameResponseDto> GetGameBykey(string key)
    {
        var game = await unitOfWork.GamesRepo.GetGameByKeyAsync(key);
        if (IsGameNotInGameStoreBd(game))
        {
            game = await GetGameFormat(key)
                ?? throw new BadRequestException("Sorry, we couldn’t find a game with the provided game key." +
                " Please check the key and try again, or contact support if you need help");
            game.ViewsCount++;
            await unitOfWork.GamesRepo.AddGameAsync(game);
        }
        else
        {
            game.ViewsCount++;
        }

        await mongoUnitOfWork.MongoProductsRepo.IncreaseGameViews(key);
        await unitOfWork.SaveChangesAsync();

        var gameResponse = EntitiesMapper.GameToGameResponse(game);
        return gameResponse;
    }

    public async Task<GameResponseDto> GetGameById(Guid id)
    {
        var game = await unitOfWork.GamesRepo.GetGameByIdAsync(id) ??
                throw new ApplicationException($"The game with key '{id}' could not be found. Please verify the game id and try again.");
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

    public async Task<Game> UpdateGameAsync(UpdateGameRequestDto game)
    {
        var gameUpdated = await unitOfWork.GamesRepo.UpdateGameAsync(game);
        if (gameUpdated == null)
        {
            gameUpdated = EntitiesMapper.UpdateGameRequestToGame(game);
            var mongoGame = await mongoUnitOfWork.MongoProductsRepo.GetGameByKeyAsync(gameUpdated.Key)
                ?? throw new NotFoundException("Game not found");
            gameUpdated.ViewsCount = mongoGame.ViewsCount;
            await unitOfWork.GamesRepo.AddGameAsync(gameUpdated);
        }

        if (game.Genres.Count > 0)
        {
            var gameGenres = await gameGenresService.RequestToGameGenres(game.Genres, gameUpdated.Id);
            await unitOfWork.GameGenresRepo.AddGameGenreAsync(gameGenres);
        }

        if (game.Platforms.Count > 0)
        {
            var gamePlatforms = await gamePlatformsService.RequestToGamePlatforms(game.Platforms, gameUpdated.Id);
            await unitOfWork.GamePlatformsRepo.AddGamePlatformAsync(gamePlatforms);
        }

        await unitOfWork.SaveChangesAsync();

        return gameUpdated;
    }

    public async Task DeleteGameAsync(string key)
    {
        await unitOfWork.GamesRepo.DeleteGameAsync(key);
    }

    public async Task<string> DownloadGame(string key)
    {
        string basePath = Directory.GetCurrentDirectory();
        var gameFile = basePath + "/GameFiles/_" + key + ".txt";
        var gameToDownload = await unitOfWork.GamesRepo.GetGameByKeyAsync(key);
        if (IsGameNotInGameStoreBd(gameToDownload))
        {
            gameToDownload = await GetGameFormat(key)
                ?? throw new BadRequestException("Sorry, we couldn’t find a game with the provided game key." +
                " Please check the key and try again, or contact support if you need help.");
        }

        var fileContent = JsonSerializer.Serialize(gameToDownload);
        if (!File.Exists(gameFile))
        {
            using StreamWriter sw = File.CreateText(gameFile);
            await sw.WriteLineAsync(fileContent);
        }

        return gameFile;
    }

    public async Task<PagedGameResponseDto> GetAllGamesAsync(FilteringParamsDto request)
    {
        var filteredGames = await EntityFrameworkQueryableExtensions
            .ToListAsync(unitOfWork.GamesRepo.GetGameFilterQueryable(request));
        filteredGames = SelectSortingOption(filteredGames, request);
        var mongoGames = await mongoUnitOfWork.MongoProductsRepo.GetallProductsAsync();
        var mappedMongoGames = EntitiesMapper.MapMongoProducts(mongoGames);
        filteredGames.AddRange(mappedMongoGames);

        var gameResponse = filteredGames.Select(g => new GameResponseDto
        {
            Name = g.Name,
            Id = g.Id,
            Description = g.Description,
            Key = g.Key,
            Price = g.Price,
            Discount = g.Discount,
            UnitInStock = g.UnitInStock,
        }).ToList();
        var totalPages = (int)Math.Ceiling((decimal)gameResponse.Count / request.PageCount);
        var gamesPerPage = gameResponse.Skip((request.Page - 1) * request.PageCount)
            .Take(request.PageCount).ToList();
        var games = new PagedGameResponseDto
        {
            Games = gamesPerPage,
            TotalPages = totalPages,
            CurrentPage = request.Page,
        };

        return games;
    }

    public async Task AddViewsCountAndKeyToMongoProducts()
    {
        var client = new MongoClient();
        var database = client.GetDatabase("Northwind");
        var collection = database.GetCollection<MongoProduct>("products");
        var products = await mongoUnitOfWork.MongoProductsRepo.GetallProductsAsync();
        foreach (var product in products)
        {
            product.GameKey = SlugCreator.GenerateSlug(product.ProductName);
            product.ViewsCount = 0;

            var filter = Builders<MongoProduct>.Filter.Eq(p => p.ProductID, product.ProductID);
            var update = Builders<MongoProduct>.Update
                .Set(p => p.GameKey, product.GameKey)
                .Set(p => p.ViewsCount, product.ViewsCount);
            await collection.UpdateOneAsync(filter, update);
        }
    }

    public async Task<List<NewGenreDto>> GetGenresByGameKey(string key)
    {
        List<NewGenreDto> genres;
        var game = await GetGameBykey(key);
        var gameGenres = await gameGenresService.GetGameGenresByGameId(game.Id);
        var genresIds = gameGenres.Select(gg => gg.GenreId).ToList();
        genres = await gameGenresService.GetGenresByIds(genresIds);

        if (genres.Count == 0)
        {
            var mongoGame = await mongoUnitOfWork.MongoProductsRepo.GetGameByKeyAsync(key);
            var categories = await mongoUnitOfWork.MongoCategoriesRepo.GetProductCategoryAsync(mongoGame.CategoryID);
            var mongoGenres = EntitiesMapper.CategoriesToGenres(categories);
            genres.AddRange(mongoGenres);
            return genres;
        }

        return genres;
    }

    public async Task<List<PlatformDto>> GetPlatformsByGameKey(string key)
    {
        List<PlatformDto> platforms;
        var game = await GetGameBykey(key);
        var gamePlatforms = await gamePlatformsService.GetGamePlatformsByGameId(game.Id);
        var platformsIds = gamePlatforms.Select(gp => gp.PlatformId).ToList();
        platforms = await gamePlatformsService.GetPlatformsByIds(platformsIds);

        return platforms;
    }

    public async Task<AllFieldsPublisherDto> GetPublisherByGameKey(string key)
    {
        AllFieldsPublisherDto publisher = null;
        var game = await unitOfWork.GamesRepo.GetGameByKeyAsync(key);
        if (game != null)
        {
            publisher = await unitOfWork.PublishersRepo.GetPublisherByIdAsync(game.PublisherId);
            return publisher;
        }

        return publisher;
    }

    public async Task<List<GameResponseDto>> GetAllGames()
    {
        var games = await unitOfWork.GamesRepo.GetAllGamesAsync();
        var mongoGames = await mongoUnitOfWork.MongoProductsRepo.GetallProductsAsync();
        var mappedMongoGames = EntitiesMapper.MapMongoProducts(mongoGames);
        games.AddRange(mappedMongoGames);

        var gameResponse = games.Select(g => new GameResponseDto
        {
            Name = g.Name,
            Id = g.Id,
            Description = g.Description,
            Key = g.Key,
            Price = g.Price,
            Discount = g.Discount,
            UnitInStock = g.UnitInStock,
        }).ToList();
        return gameResponse;
    }

    private static List<Game> SelectSortingOption(List<Game> games, FilteringParamsDto request)
    {
        if (request.Sort != null)
        {
            switch (request.Sort)
            {
                case "Most popular":
                    games = SortByPopularity(games);
                    return games;
                case "Most Commented":
                    games = SortByMostComment(games);
                    return games;
                case "Price ASC":
                    games = SortByCheapest(games);
                    return games;
                case "Price DESC":
                    games = SortByMostExpensive(games);
                    return games;
                case "New":
                    games = SortByDate(games);
                    return games;
                default: return games;
            }
        }

        return games;
    }

    private static List<Game> SortByPopularity(List<Game> games)
    {
        games = [.. games.OrderByDescending(g => g.ViewsCount)];
        return games;
    }

    private static List<Game> SortByDate(List<Game> games)
    {
        games = [.. games.OrderByDescending(g => g.CreatedAt)];
        return games;
    }

    private static List<Game> SortByMostComment(List<Game> games)
    {
        games = [.. games.OrderByDescending(g => g.Comments.Count)];
        return games;
    }

    private static List<Game> SortByMostExpensive(List<Game> games)
    {
        games = [.. games.OrderByDescending(g => g.Price)];
        return games;
    }

    private static List<Game> SortByCheapest(List<Game> games)
    {
        games = [.. games.OrderBy(g => g.Price)];
        return games;
    }

    private async Task<Game> RequestToGame(NewGameRequest game, Guid gameGuid)
    {
        if (await unitOfWork.GamesRepo.GameExistsAsync(game.Game.Name))
        {
            throw new ConflictException("It looks like this game is already in our system. No need to add it again!");
        }

        if (game.Game.Key.IsNullOrEmpty())
        {
            game.Game.Key = SlugCreator.GenerateSlug(game.Game.Name);
        }

        var newGame = new Game
        {
            Id = gameGuid,
            Name = game.Game.Name,
            Key = game.Game.Key,
            Description = game.Game.Description,
            Price = game.Game.Price,
            UnitInStock = game.Game.UnitInStock,
            Discount = game.Game.Discount,
            PublisherId = game.Publisher,
            CreatedAt = DateTime.Now,
            ViewsCount = 0,
        };

        return newGame;
    }

    private async Task<Game> GetGameFormat(string key)
    {
        Game game;

        var mongoProduct = await mongoUnitOfWork.MongoProductsRepo.GetGameByKeyAsync(key)
            ?? throw new BadRequestException("Game not found by this game key");
        game = EntitiesMapper.ProductToGame(mongoProduct);
        var supplierName = await mongoUnitOfWork.MongoSuppliersRepo.GetSupplierById(mongoProduct.SupplierID);
        var publishers = await unitOfWork.PublishersRepo.GetAllPublishersAsync();
        var publisher = publishers.FirstOrDefault(p => p.CompanyName == supplierName);
        game.PublisherId = publisher.Id;
        return game;
    }

    private static bool IsGameNotInGameStoreBd(Game? game)
    {
        return game == null;
    }
}
