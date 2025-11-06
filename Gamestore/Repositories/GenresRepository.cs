using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class GenresRepository(DataContext context, IMapper mapper) : IGenresRepository
{
    public async Task<Genre> AddGenreAsync(GenreRequestDto genre)
    {
        if (await GenreExists(genre.Genre.Name))
        {
            throw new ArgumentException("Genre already Exsists");
        }

        var newGenre = mapper.Map<Genre>(genre.Genre);
        newGenre.Id = Guid.NewGuid();
        try
        {
            await context.Genres.AddAsync(newGenre);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }

        return newGenre;
    }

    public async Task<List<AllGenresResponseDto>> GetAllGenresAsync()
    {
        var genres = await context.Genres
            .ProjectTo<AllGenresResponseDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return genres;
    }

    public async Task<NewGenreDto> GetGenreByIdAsync(Guid id)
    {
        var genre = await context.Genres
            .ProjectTo<NewGenreDto>(mapper.ConfigurationProvider)
            .SingleOrDefaultAsync(g => g.Id == id);
        return genre ?? throw new Exception("There is no genre registered with this specific Id");
    }

    public async Task<List<NewGenreDto>> GetGenresByIds(List<Guid> genresIds)
    {
        return await context.Genres
            .Where(genre => genresIds.Contains(genre.Id))
            .Select(genre => new NewGenreDto
            {
                Id = genre.Id,
                Name = genre.Name,
                ParentGenreId = genre.ParentGenreId,
            })
            .ToListAsync();
    }

    public async Task<List<GenreByParentDto>> GetGenreByParentId(Guid id)
    {
        var genres = await context.Genres
            .Where(p => p.ParentGenreId == id)
            .ProjectTo<GenreByParentDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return genres;
    }

    public async Task<Genre> UpdateGenreAsync(UpdateGenreDto genre)
    {
        var genreToUpdate = await context.Genres
            .Where(g => g.Id == genre.Genre.Id)
            .SingleOrDefaultAsync();
        genreToUpdate.Name = genre.Genre.Name;
        genreToUpdate.ParentGenreId = genre.Genre.ParentGenreId;
        await context.SaveChangesAsync();

        return genreToUpdate;
    }

    public async Task DeleteGenreAsync(Guid id)
    {
        var gameToDelete = await context.Genres
            .Where(g => g.Id == id)
            .SingleOrDefaultAsync();
        if (gameToDelete != null)
        {
            context.Genres.Remove(gameToDelete);
        }

        await context.SaveChangesAsync();
    }

    public async Task<List<Genre>> GetAllFullGenresAsync()
    {
        var genres = await context.Genres
            .ToListAsync();
        return genres;
    }

    public async Task<Genre> GetFullGenreByIdAsync(Guid id)
    {
        var genre = await context.Genres
            .SingleOrDefaultAsync(g => g.Id == id);
        return genre ?? throw new Exception("There is no genre registered with this specific Id");
    }

    private async Task<bool> GenreExists(string name)
    {
        return await context.Genres.AnyAsync(g => g.Name == name);
    }
}
