using Gamestore.Dtos;
using Gamestore.Models;

namespace Gamestore.Interfaces;

public interface IGamePlatformsRepository
{
    Task AddGamePlatformAsync(ICollection<GamePlatform> games);

    Task<List<GameResponseDto>> GetGamesByPlatformId(Guid platformId);

    bool GamePlatformsDoesNotExist(Guid gameId, Guid platformId);

    Task DeleteGamePlatformsAsync(Guid gameId);

    Task<List<GamePlatform>> GetGamePlatformsByGameId(Guid gameId);
}
