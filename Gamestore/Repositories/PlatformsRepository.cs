using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class PlatformsRepository(DataContext context, IMapper mapper) : IPlatformsRepository
{
    public async Task<Platform> AddNewPlatform(PlatformRequestDto platform)
    {
        var newPlatform = mapper.Map<Platform>(platform.Platform);
        newPlatform.Id = Guid.NewGuid();
        await context.Platforms.AddAsync(newPlatform);
        await context.SaveChangesAsync();
        return newPlatform;
    }

    public async Task<PlatformDto> GetPlatformById(Guid id)
    {
        var platform = await context.Platforms
            .ProjectTo<PlatformDto>(mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(p => p.Id == id);
        return platform;
    }

    public async Task<List<PlatformDto>> GetPlatformsByIds(List<Guid> platformsIds)
    {
        return await context.Platforms
            .Where(platform => platformsIds.Contains(platform.Id))
            .Select(platform => new PlatformDto
            {
                Type = platform.Type,
                Id = platform.Id,
            }).ToListAsync();
    }

    public async Task<IEnumerable<PlatformDto>> GetAllPlatforms()
    {
        IEnumerable<PlatformDto> platforms = await context.Platforms
            .ProjectTo<PlatformDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return platforms;
    }

    public async Task<Platform> UpdatePlatform(PlatformDto platform)
    {
        var platformToUpdate = await context.Platforms.SingleOrDefaultAsync(p => p.Id == platform.Id) ?? throw new Exception("Platform not found");
        platformToUpdate.Type = platform.Type;
        await context.SaveChangesAsync();
        return platformToUpdate;
    }

    public async Task DeletePlatform(Guid platformId)
    {
        var platformToDelete = await context.Platforms.Where(p => p.Id == platformId)
            .SingleOrDefaultAsync() ?? throw new Exception("Platform not found");
        context.Platforms.Remove(platformToDelete);
        await context.SaveChangesAsync();
    }
}
