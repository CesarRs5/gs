using Gamestore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Gamestore.Middlewares;

public class AddGamesHeaderMiddleware(RequestDelegate next, IMemoryCache cache)
{
    private readonly RequestDelegate _next = next;
    private readonly IMemoryCache _cache = cache;

    public async Task InvokeAsync(HttpContext context)
    {
        var dataContext = context.RequestServices.GetRequiredService<DataContext>();

        var totalGamesCount = await _cache.GetOrCreateAsync("TotalGamesCount", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);

            var games = await dataContext.Games.ToListAsync();
            return games.Count;
        });

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["x-total-numbers-of-games"] = totalGamesCount.ToString();
            return Task.CompletedTask;
        });

        await _next(context);
    }
}