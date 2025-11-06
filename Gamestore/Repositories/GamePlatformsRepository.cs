using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class GamePlatformsRepository(DataContext context, IMapper mapper) : IGamePlatformsRepository
{
    public async Task AddGamePlatformAsync(ICollection<GamePlatform> games)
    {
        await context.GamePlatforms.AddRangeAsync(games);
    }

    public async Task<List<GameResponseDto>> GetGamesByPlatformId(Guid platformId)
    {
        var games = await context.GamePlatforms
            .Where(gg => gg.PlatformId == platformId)
            .Select(gg => gg.Game)
            .ProjectTo<GameResponseDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return games;
    }

    public bool GamePlatformsDoesNotExist(Guid gameId, Guid platformId)
    {
        return !context.GamePlatforms.Any(gg => gg.GameId == gameId && gg.PlatformId == platformId);
    }

    public async Task DeleteGamePlatformsAsync(Guid gameId)
    {
        var gamePlatforms = await context.GamePlatforms
            .Where(g => g.GameId == gameId)
            .ToListAsync();

        if (gamePlatforms.Count > 0)
        {
            context.GamePlatforms.RemoveRange(gamePlatforms);
        }
    }

    public async Task<List<GamePlatform>> GetGamePlatformsByGameId(Guid gameId)
    {
        var gamePlatforms = await context.GamePlatforms
            .Where(gg => gg.GameId == gameId)
            .ToListAsync();

        return gamePlatforms;
    }
}
