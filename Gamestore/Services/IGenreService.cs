using Gamestore.Dtos;

namespace Gamestore.Services;

public interface IGenreService
{
    Task<bool> IsACycleReference(NewGenreDto genre);
}
