using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Services;

public interface IGameGenresService
{
    Task<List<GameGenre>> GetGameGenresByGameId(Guid gameId);

    Task<NewGenreDto> GetGenreByIdAsync(Guid id);

    Task<List<NewGenreDto>> GetGenresByIds(List<Guid> genresIds);

    Task<List<GameGenre>> RequestToGameGenres(ICollection<Guid> genres, Guid gameGuid);
}
