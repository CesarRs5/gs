using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Services;

public interface IGameService
{
    Task<Game> AddNewGameAsync(NewGameRequest game);

    Task<GameResponseDto> GetGameBykey(string key);

    Task<GameResponseDto> GetGameById(Guid id);

    Task<Game> UpdateGameAsync(UpdateGameRequestDto game);

    Task DeleteGameAsync(string key);

    Task<string> DownloadGame(string key);

    Task<PagedGameResponseDto> GetAllGamesAsync(FilteringParamsDto request);

    Task<List<NewGenreDto>> GetGenresByGameKey(string key);

    Task<List<PlatformDto>> GetPlatformsByGameKey(string key);

    Task<AllFieldsPublisherDto> GetPublisherByGameKey(string key);

    Task AddViewsCountAndKeyToMongoProducts();

    Task<List<GameResponseDto>> GetAllGames();
}
