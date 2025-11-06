using System.Text.Json;
using Gamestore.Models;

namespace Gamestore.Data;

public class Seed
{
    private readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedGenresAsync(DataContext context)
    {
        if (context.Genres.Any())
        {
            return;
        }

        var data = await File.ReadAllTextAsync("data/GenresSeed.json");
        var genres = JsonSerializer.Deserialize<List<Genre>>(data, _options);

        foreach (var genre in genres)
        {
            await context.Genres.AddAsync(genre);
        }

        await context.SaveChangesAsync();
    }

    public async Task SeedPlatformsAsync(DataContext context)
    {
        if (context.Platforms.Any())
        {
            return;
        }

        var data = await File.ReadAllTextAsync("data/PlatformsSeed.json");
        var platforms = JsonSerializer.Deserialize<List<Platform>>(data, _options);

        foreach (var platform in platforms)
        {
            await context.Platforms.AddAsync(platform);
        }

        await context.SaveChangesAsync();
    }

    public async Task SeedPublishersAsync(DataContext context)
    {
        if (context.Publishers.Any())
        {
            return;
        }

        var data = await File.ReadAllTextAsync("data/PublisherSeed.json");
        var publishers = JsonSerializer.Deserialize<List<Publisher>>(data, _options);

        foreach (var publisher in publishers)
        {
            await context.Publishers.AddAsync(publisher);
        }

        await context.SaveChangesAsync();
    }
}
