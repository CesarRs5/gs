using Gamestore.Dtos;
using Gamestore.Interfaces;

namespace Gamestore.Services;

public class GenreService(IGenresRepository genresRepo) : IGenreService
{
    public async Task<bool> IsACycleReference(NewGenreDto genre)
    {
        var genres = await genresRepo.GetAllFullGenresAsync();

        var genreDict = genres.ToDictionary(g => g.Id);

        var visitedGenres = new HashSet<Guid> { genre.Id };
        var actualGenreId = genre.ParentGenreId;

        while (actualGenreId.HasValue)
        {
            var actualNonNullableId = actualGenreId.Value;
            if (visitedGenres.Contains(actualNonNullableId))
            {
                return true;
            }

            visitedGenres.Add(actualNonNullableId);

            if (genreDict.TryGetValue(actualNonNullableId, out var actualGenre))
            {
                actualGenreId = actualGenre.ParentGenreId;
            }
            else
            {
                break;
            }
        }

        return false;
    }
}
