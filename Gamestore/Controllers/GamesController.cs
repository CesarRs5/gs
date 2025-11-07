using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Models;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class GamesController(
    IGameService gameService,
    IOrderGamesService orderGamesService,
    IGameCommentsService gameCommentsService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Game>> AddNewGameAsync(NewGameRequest game)
    {
        if (string.IsNullOrEmpty(game.Game.Name) || game == null)
        {
            throw new BadRequestException("It looks like some required information is missing. Please provide a valid game name and try again. ");
        }

        if (game.Genres.Count == 0 || game.Platforms.Count == 0)
        {
            throw new BadRequestException("Every game needs to have at least one genre and one platform to proceed. Please make sure to include them before adding the game.");
        }

        var newGame = await gameService.AddNewGameAsync(game);

        return newGame;
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<GameResponseDto>> GetGameByKeyAsync(string key)
    {
        var game = await gameService.GetGameBykey(key);
        return Ok(game);
    }

    [HttpGet("find/{id}")]
    public async Task<ActionResult<GameResponseDto>> GetGameByIdAsync(Guid id)
    {
        var game = await gameService.GetGameById(id);
        return Ok(game);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateGameAsync(UpdateGameRequestDto game)
    {
        await gameService.UpdateGameAsync(game);

        return NoContent();
    }

    [HttpDelete("{key}")]
    public async Task<ActionResult> DeleteGameByKeyAsync(string key)
    {
        if (await gameService.GetGameBykey(key) == null)
        {
            return BadRequest("This game does not exist");
        }

        await gameService.DeleteGameAsync(key);
        return NoContent();
    }

    [HttpGet("{key}/file")]
    public async Task<string> DownloadGameAsync(string key)
    {
        var path = await gameService.DownloadGame(key);
        if (System.IO.File.Exists(path))
        {
            using var sr = System.IO.File.OpenRead(path);
            if (sr.Length > 0)
            {
                return "File downloading is started";
            }
        }

        throw new ConflictException("We're sorry, but we encountered an issue while trying to download the game. Please check your connection or try again later.");
    }

    [HttpGet]
    public async Task<ActionResult<PagedGameResponseDto>> GetAllGamesAsync([FromQuery] FilteringParamsDto request)
    {
        var pagedGames = await gameService.GetAllGamesAsync(request);
        return Ok(pagedGames);
    }

    [HttpGet("{key}/genres")]
    public async Task<ActionResult<List<NewGenreDto>>> GetGenresByGameKeyAsync(string key)
    {
        var genres = await gameService.GetGenresByGameKey(key);

        return Ok(genres);
    }

    [HttpGet("{key}/platforms")]
    public async Task<ActionResult<List<PlatformDto>>> GetPlatformByGameKeyAsync(string key)
    {
        var platforms = await gameService.GetPlatformsByGameKey(key);

        return Ok(platforms);
    }

    [HttpGet("{key}/publishers")]
    public async Task<ActionResult<AllFieldsPublisherDto>> GetPublisherByGameKeyAsync(string key)
    {
        var publisher = await gameService.GetPublisherByGameKey(key);
        return Ok(publisher);
    }

    [HttpPost("{key}/buy")]
    public async Task<ActionResult> AddGameToCartAsync(string key)
    {
        var customerId = Guid.Parse("b7e2c1a2-4f3a-4e2e-9c1d-8a2f7e5b6c3d");
        await orderGamesService.AddGameToCartAsync(key, customerId);
        return Ok();
    }

    [HttpPost("{key}/comments")]
    public async Task<ActionResult> AddCommentsAsync(string key, AddCommentRequestDto comment)
    {
        if (string.IsNullOrWhiteSpace(comment.Comment?.Name) || string.IsNullOrWhiteSpace(comment.Comment.Body))
        {
            throw new BadRequestException("Name and Body are required.");
        }

        await gameCommentsService.AddCommentAsync(key, comment);
        return Ok();
    }

    [HttpGet("{key}/comments")]
    public async Task<ActionResult> GetAllCommentsByGameKeyAsync(string key)
    {
        var comments = await gameCommentsService.GetCommentsByGameKeyAsync(key);
        return Ok(comments);
    }

    [HttpDelete("{key}/comments/{id}")]
    public async Task<ActionResult> DeleteGameAsync(string key, Guid id)
    {
        var commentId = await gameCommentsService.DeleteCommentAsync(key, id);
        return Ok(commentId);
    }

    [HttpGet("pagination-options")]
    public List<string> ShowPaginationsOptions()
    {
        List<string> options = [
                "10",
                "20",
                "50",
                "100",
                "all",
                ];

        return options;
    }

    [HttpGet("sorting-options")]
    public List<string> ShowSortingOptions()
    {
        List<string> options = [
                "Most popular",
                "Most commented",
                "Price ASC",
                "Price DESC",
                "New"
                ];

        return options;
    }

    [HttpGet("publish-date-options")]
    public List<string> ShowPublishDateOptions()
    {
        List<string> options = [
                 "last week",
                 "last month",
                 "last year",
                 "2 years",
                 "3 years"
                ];

        return options;
    }
}