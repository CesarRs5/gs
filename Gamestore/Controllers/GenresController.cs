using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class GenresController(
    IGenreService genreService,
    IGameGenresRepository gameGenresRepo,
    IGenresRepository genresRepo) : ControllerBase
{
    [HttpGet("{id}/games")]
    public async Task<List<GameResponseDto>> GetGamesByGenres(Guid id)
    {
        var games = await gameGenresRepo.GetGamesByGenreId(id);
        return games;
    }

    [HttpPost]
    public async Task<ActionResult<Genre>> AddGenreAsync(GenreRequestDto genre)
    {
        if (genre.Genre.Name.IsNullOrEmpty())
        {
            return BadRequest("The genre name is required and cannot be null or empty. Please provide a valid genre name!");
        }

        await genresRepo.AddGenreAsync(genre);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<List<AllGenresResponseDto>>> GetAllGenresAsync()
    {
        var allGenres = await genresRepo.GetAllGenresAsync();
        return allGenres.Count == 0 ? throw new ArgumentException("There is no any genre registered yet ") : (ActionResult<List<AllGenresResponseDto>>)allGenres;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<NewGenreDto>> GetGenreByIdAsync(Guid id)
    {
        var genre = await genresRepo.GetGenreByIdAsync(id);
        return genre;
    }

    [HttpGet("{id}/genres")]
    public async Task<ActionResult<List<GenreByParentDto>>> GetGenreByParentIdAsync(Guid id)
    {
        var genres = await genresRepo.GetGenreByParentId(id);
        return genres;
    }

    [HttpPut]
    public async Task<ActionResult<Genre>> UpdateGenreAsync(UpdateGenreDto genre)
    {
        if (genre.Genre.Name.IsNullOrEmpty())
        {
            return BadRequest("The genre name is required and cannot be null or empty. Please provide a valid genre name!");
        }

        if (await genreService.IsACycleReference(genre.Genre))
        {
            return BadRequest("Sorry, the gender you entered seems to have a repetitive format; please double-check it and try again.");
        }

        await genresRepo.UpdateGenreAsync(genre);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task DeleteGenreAsync(Guid id)
    {
        await genresRepo.DeleteGenreAsync(id);
    }
}
