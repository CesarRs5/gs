using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Services;

public interface IGamePlatformsService
{
    Task<List<GamePlatform>> GetGamePlatformsByGameId(Guid gameId);

    Task<PlatformDto> GetPlatformById(Guid id);

    Task<List<PlatformDto>> GetPlatformsByIds(List<Guid> platformsIds);

    Task<ICollection<GamePlatform>> RequestToGamePlatforms(ICollection<Guid> platforms, Guid gameGuid);
}
