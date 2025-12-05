using System.ComponentModel.DataAnnotations;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Repositories;

public class GamesRepository(DataContext context, IMapper mapper) : IGamesRepository
{
    public async Task AddGameAsync(Game newGame)
    {
        await context.Games.AddAsync(newGame);
    }

    public async Task DeleteGameAsync(string key)
    {
        var gameToDelete = await context.Games.FirstOrDefaultAsync(k => k.Key == key) ??
            throw new ValidationException("This game doesnt exist");
        context.Games.Remove(gameToDelete);
        await context.SaveChangesAsync();
    }

    public async Task<bool> GameExistsAsync(string name)
    {
        return await context.Games.AnyAsync(x => x.Name == name);
    }

    public async Task<List<GameResponseDto>> GetAllGames()
    {
        var allGames = await context.Games
            .ProjectTo<GameResponseDto>(mapper.ConfigurationProvider)
            .ToListAsync();
        return allGames;
    }

    public async Task<Game> GetGameByIdAsync(Guid id)
    {
        var game = await context.Games.FirstOrDefaultAsync(x => x.Id == id);
        return game;
    }

    public async Task<Game> GetGameByKeyAsync(string key)
    {
        var game = await context.Games.FirstOrDefaultAsync(x => x.Key == key);
        return game;
    }

    public async Task<Game> UpdateGameAsync(UpdateGameRequestDto game)
    {
        var gameToUpdate = await context.Games.SingleOrDefaultAsync(i => i.Id == game.Game.Id);
        if (gameToUpdate != null)
        {
            gameToUpdate.Name = game.Game.Name;
            gameToUpdate.Key = game.Game.Key;
            gameToUpdate.Description = game.Game.Description;
            gameToUpdate.Price = game.Game.Price;
            gameToUpdate.Discount = game.Game.Discount;
            gameToUpdate.UnitInStock = game.Game.UnitInStock;
            gameToUpdate.PublisherId = game.Publisher;
        }

        return gameToUpdate;
    }

    public async Task<List<GameResponseDto>> GetGamesByPublisherId(Guid id)
    {
        var games = await context.Games.Where(g => g.PublisherId == id)
            .Select(g => new GameResponseDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                UnitInStock = g.UnitInStock,
                Price = g.Price,
                Key = g.Key,
                Discount = g.Discount,
            }).ToListAsync();
        return games;
    }

    public IQueryable<Game> GetGameFilterQueryable(FilteringParamsDto request)
    {
        var game = context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .Include(g => g.Comments)
            .AsQueryable();

        if (request.Genres != null & request.Genres.Count >= 1)
        {
            game = game.Where(g => g.GameGenres != null && g.GameGenres
            .Any(gg => request.Genres.Contains(gg.GenreId)));
        }

        if (request.Platforms != null & request.Platforms.Count >= 1)
        {
            game = game.Where(g => g.GamePlatforms != null && g.GamePlatforms.Any(gg => request.Platforms.Contains(gg.PlatformId)));
        }

        if (request.Publishers != null & request.Publishers.Count >= 1)
        {
            game = game.Where(g => request.Publishers.Contains(g.PublisherId));
        }

        if (request.MaxPrice != null & request.MinPrice != null)
        {
            game = game.Where(g => g.Price >= request.MinPrice & g.Price <= request.MaxPrice);
        }

        if (!request.Name.IsNullOrEmpty() && request.Name.Length >= 3)
        {
            game = game.Where(g => g.Name.Contains(request.Name));
        }

        return game;
    }

    public async Task<List<Game>> GetAllGamesAsync()
    {
        var games = await context.Games.ToListAsync();
        return games;
    }
}
