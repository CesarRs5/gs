using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;

namespace Gamestore.Services;

public class GameGenresService(
    IGameGenresRepository gameGenresRepository,
    IGenresRepository genresRepo) : IGameGenresService
{
    public async Task<List<GameGenre>> GetGameGenresByGameId(Guid gameId)
    {
        var gameGenres = await gameGenresRepository.GetGameGenresByGameId(gameId);
        return gameGenres;
    }

    public async Task<NewGenreDto> GetGenreByIdAsync(Guid id)
    {
        var genre = await genresRepo.GetGenreByIdAsync(id);
        return genre;
    }

    public async Task<List<NewGenreDto>> GetGenresByIds(List<Guid> genresIds)
    {
        var genres = await genresRepo.GetGenresByIds(genresIds);
        return genres ?? throw new Exception("We could not find any genre associated to this game");
    }

    public async Task<List<GameGenre>> RequestToGameGenres(ICollection<Guid> genres, Guid gameGuid)
    {
        List<GameGenre> gameGenres = [];
        if (IsThereAnyGenreId(genres))
        {
            await gameGenresRepository.DeleteGameGenresAsync(gameGuid);
            foreach (var genre in genres)
            {
                if (await gameGenresRepository.GameGenreDoesNotExist(gameGuid, genre))
                {
                    var gameGenre = new GameGenre
                    {
                        GameId = gameGuid,
                        GenreId = genre,
                    };
                    gameGenres.Add(gameGenre);
                }
            }
        }

        return gameGenres;
    }

    private static bool IsThereAnyGenreId(ICollection<Guid> genres)
    {
        return genres.Count > 0;
    }
}
