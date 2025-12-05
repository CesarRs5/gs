using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IGamesRepository
{
    Task AddGameAsync(Game newGame);

    Task<Game> GetGameByKeyAsync(string key);

    Task<Game> GetGameByIdAsync(Guid id);

    Task<Game> UpdateGameAsync(UpdateGameRequestDto game);

    Task DeleteGameAsync(string key);

    Task<List<GameResponseDto>> GetAllGames();

    Task<bool> GameExistsAsync(string name);

    Task<List<GameResponseDto>> GetGamesByPublisherId(Guid id);

    IQueryable<Game> GetGameFilterQueryable(FilteringParamsDto request);

    Task<List<Game>> GetAllGamesAsync();
}
