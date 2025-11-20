using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Models;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]

public class CommentsController(IGameCommentsService gameCommentsService) : ControllerBase
{
    [HttpGet("ban/durations")]
    public List<string> GetBanDurations()
    {
        List<string> durations = [
            "1 day",
            "1 week",
            "1 month",
            "permanent",
            ];

        return durations;
    }

    [HttpPost("ban")]
    public BannedUser BanUserByNameAsync(BanRequestDto banRequest)
    {
        var bannedUser = gameCommentsService.BanUser(banRequest);
        return bannedUser != null ? throw new BadRequestException("kddkdm") : bannedUser;
    }
}
