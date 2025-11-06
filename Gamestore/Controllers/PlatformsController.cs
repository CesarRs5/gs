using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class PlatformsController(
    IGamePlatformsRepository gamePlatformsRepo,
    IPlatformsRepository platformsRepository) : ControllerBase
{
    [HttpGet("{id}/games")]
    public async Task<List<GameResponseDto>> GetGamesByPlatformId(Guid id)
    {
        var games = await gamePlatformsRepo.GetGamesByPlatformId(id);
        return games;
    }

    [HttpPost]
    public async Task<ActionResult<Platform>> AddNewPlatformAsync(PlatformRequestDto platform)
    {
        if (platform.Platform.Type.IsNullOrEmpty())
        {
            return BadRequest("The platform type is required and cannot be null or empty. Please provide a valid platform type!");
        }

        var newPlatform = await platformsRepository.AddNewPlatform(platform);
        return newPlatform;
    }

    [HttpGet("{id}")]
    public async Task<PlatformDto> GetPlatformByIdAsync(Guid id)
    {
        var platform = await platformsRepository.GetPlatformById(id);
        return platform;
    }

    [HttpGet]
    public async Task<IEnumerable<PlatformDto>> GetAllPlatformsAsync()
    {
        var platforms = await platformsRepository.GetAllPlatforms();
        return platforms;
    }

    [HttpPut]
    public async Task<ActionResult> UpdatePlatformAsync(UpdatePlatformDto platform)
    {
        if (platform.Platform.Type.IsNullOrEmpty())
        {
            return BadRequest("The platform type is required and cannot be null or empty. Please provide a valid platform type!");
        }

        await platformsRepository.UpdatePlatform(platform.Platform);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Guid>> DeletePlatformAsync(Guid id)
    {
        await platformsRepository.DeletePlatform(id);
        return id;
    }
}
