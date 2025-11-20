using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IGameGenresRepository
{
    Task AddGameGenreAsync(List<GameGenre> gameGenres);

    Task<bool> GameGenreExistsAsync(Guid gameId, Guid genreId);

    Task<bool> GameGenreDoesNotExist(Guid gameId, Guid genreId);

    Task<List<GameResponseDto>> GetGamesByGenreId(Guid genreId);

    Task DeleteGameGenresAsync(Guid gameId);

    Task<List<GameGenre>> GetGameGenresByGameId(Guid gameId);
}
