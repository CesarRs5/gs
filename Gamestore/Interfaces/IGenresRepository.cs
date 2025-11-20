using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IGenresRepository
{
    Task<Genre> AddGenreAsync(GenreRequestDto genre);

    Task<List<AllGenresResponseDto>> GetAllGenresAsync();

    Task<NewGenreDto> GetGenreByIdAsync(Guid id);

    Task<List<NewGenreDto>> GetGenresByIds(List<Guid> genresIds);

    Task<List<GenreByParentDto>> GetGenreByParentId(Guid id);

    Task<Genre> UpdateGenreAsync(UpdateGenreDto genre);

    Task DeleteGenreAsync(Guid id);

    Task<List<Genre>> GetAllFullGenresAsync();

    Task<Genre> GetFullGenreByIdAsync(Guid id);
}
