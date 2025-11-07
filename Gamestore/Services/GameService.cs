using System.Text.Json;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Extension;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Services;

public class GameService(
    IGamesRepository gameRepo,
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
        var game = await gameRepo.GetGameByKeyAsync(key)
            ?? throw new NotFoundException($"The game with key '{key}' could not be found. Please verify the game key and try again.");
        game.ViewsCount++;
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
        await unitOfWork.SaveChangesAsync();
        return gameResponse;
    }

    public async Task<GameResponseDto> GetGameById(Guid id)
    {
        var game = await gameRepo.GetGameByIdAsync(id) ??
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
        var gameUpdated = await gameRepo.UpdateGameAsync(game) ?? throw new NotFoundException($"El juego que desea actualizar no existe. Por favor, verifique el identificador {game.Game.Id} proporcionado y vuelva a intentarlo.");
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
        await gameRepo.DeleteGameAsync(key);
    }

    public async Task<string> DownloadGame(string key)
    {
        string basePath = Directory.GetCurrentDirectory();
        var gameFile = basePath + "/GameFiles/_" + key + ".txt";
        var gameToDownload = await gameRepo.GetGameByKeyAsync(key) ?? throw new NotFoundException("The game you are trying to download could not be found with the provided game key. Please verify the game key and try again.");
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
        var filteredGames = await unitOfWork.GamesRepo.GetGameFilterQueryable(request).ToListAsync();
        filteredGames = SelectSortingOption(filteredGames, request);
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

    public async Task<List<NewGenreDto>> GetGenresByGameKey(string key)
    {
        List<NewGenreDto> genres;
        var game = await GetGameBykey(key);
        var gameGenres = await gameGenresService.GetGameGenresByGameId(game.Id);
        var genresIds = gameGenres.Select(gg => gg.GenreId).ToList();
        genres = await gameGenresService.GetGenresByIds(genresIds);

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
        var game = await gameRepo.GetGameByKeyAsync(key) ?? throw new NotFoundException("no encontre nada");
        var publisher = await unitOfWork.PublishersRepo.GetPublisherByIdAsync(game.PublisherId);

        return publisher ?? throw new NotFoundException("We couldn't find any publisher associated with the provided game key. " +
                "Please double-check and try again! ");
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
        if (await gameRepo.GameExistsAsync(game.Game.Name))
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
}
