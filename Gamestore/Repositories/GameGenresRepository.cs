using AutoMapper;
using AutoMapper.QueryableExtensions;
using Gamestore.Data;
using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Gamestore.Models;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class GameGenresRepository(DataContext context, IMapper mapper) : IGameGenresRepository
{
    public async Task AddGameGenreAsync(List<GameGenre> gameGenres)
    {
        await context.GameGenres.AddRangeAsync(gameGenres);
    }

    public async Task<bool> GameGenreExistsAsync(Guid gameId, Guid genreId) =>
         await context.GameGenres.AnyAsync(g => g.GameId == gameId && g.GenreId == genreId);

    public async Task<bool> GameGenreDoesNotExist(Guid gameId, Guid genreId)
    {
        return !await context.GameGenres.AnyAsync(gg => gg.GameId == gameId && gg.GenreId == genreId);
    }

    public async Task<List<GameResponseDto>> GetGamesByGenreId(Guid genreId)
    {
        var games = await context.GameGenres
            .Where(gg => gg.GenreId == genreId)
            .Select(gg => gg.Game)
            .ProjectTo<GameResponseDto>(mapper.ConfigurationProvider)
            .ToListAsync() ?? throw new NotFoundException("No games are currently associated with this genre. You can explore other genres or add new games under this genre.");
        return games;
    }

    public async Task DeleteGameGenresAsync(Guid gameId)
    {
        var gameGenres = await context.GameGenres
            .Where(g => g.GameId == gameId)
            .ToListAsync();
        if (gameGenres.Count > 0)
        {
            context.GameGenres.RemoveRange(gameGenres);
        }
    }

    public async Task<List<GameGenre>> GetGameGenresByGameId(Guid gameId)
    {
        var gameGenres = await context.GameGenres
            .Where(gg => gg.GameId == gameId)
            .ToListAsync() ??
            throw new NotFoundException("We couldn't find any genres linked to this game. Please verify the game ID or add genres to this game");

        return gameGenres;
    }
}
