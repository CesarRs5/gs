using System.Text.Json;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Extension;
using Gamestore.Interfaces;
using Gamestore.Models;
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

    public async Task<List<GameResponseDto>> GetAllGamesAsync()
    {
        var allGames = await gameRepo.GetAllGames();

        return allGames;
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
        };

        return newGame;
    }
}
