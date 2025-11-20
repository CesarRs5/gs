using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;

namespace Gamestore.Services;

public class GamePlatformsService(
    IGamePlatformsRepository gamePlatformsRepository,
    IPlatformsRepository platformsRepo) : IGamePlatformsService
{
    public async Task<List<GamePlatform>> GetGamePlatformsByGameId(Guid gameId)
    {
        var gamePlatforms = await gamePlatformsRepository.GetGamePlatformsByGameId(gameId);
        return gamePlatforms;
    }

    public async Task<PlatformDto> GetPlatformById(Guid id)
    {
        var platform = await platformsRepo.GetPlatformById(id);
        return platform;
    }

    public async Task<List<PlatformDto>> GetPlatformsByIds(List<Guid> platformsIds)
    {
        var platforms = await platformsRepo.GetPlatformsByIds(platformsIds) ??
            throw new NotFoundException("It seems there are no genres associated with this game yet. Please verify the game or consider adding genres.");
        return platforms;
    }

    public async Task<ICollection<GamePlatform>> RequestToGamePlatforms(ICollection<Guid> platforms, Guid gameGuid)
    {
        ICollection<GamePlatform> gamePlatforms = [];
        if (IsThereAnyPlatformId(platforms))
        {
            await gamePlatformsRepository.DeleteGamePlatformsAsync(gameGuid);
            foreach (var platform in platforms)
            {
                if (gamePlatformsRepository.GamePlatformsDoesNotExist(gameGuid, platform))
                {
                    var gamePlatform = new GamePlatform
                    {
                        GameId = gameGuid,
                        PlatformId = platform,
                    };
                    gamePlatforms.Add(gamePlatform);
                }
            }
        }

        return gamePlatforms;
    }

    private static bool IsThereAnyPlatformId(ICollection<Guid> platforms)
    {
        return platforms.Count > 0;
    }
}
