using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IPlatformsRepository
{
    Task<Platform> AddNewPlatform(PlatformRequestDto platform);

    Task<PlatformDto> GetPlatformById(Guid id);

    Task<List<PlatformDto>> GetPlatformsByIds(List<Guid> platformsIds);

    Task<IEnumerable<PlatformDto>> GetAllPlatforms();

    Task<Platform> UpdatePlatform(PlatformDto platform);

    Task DeletePlatform(Guid platformId);
}
