using System.Text.Json;
using Gamestore.Models;
using MongoDB.Driver;

namespace Gamestore.Data;

public class Seed(List<Genre> extraGenres)
{
    private readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedGenresAsync(DataContext context)
    {
        if (context.Genres.Any())
        {
            return;
        }

        var data = await File.ReadAllTextAsync("data/GenresSeed.json");
        var genresToAdd = JsonSerializer.Deserialize<List<Genre>>(data, _options);
        genresToAdd.AddRange(extraGenres);

        await context.Genres.AddRangeAsync(genresToAdd);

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
        IMongoClient client = new MongoClient();
        var mongoPublishers = new MongoPublishers(client);
        var suppliers = await mongoPublishers.GetMongoSuppliers();
        publishers.AddRange(suppliers);

        foreach (var publisher in publishers)
        {
            await context.Publishers.AddAsync(publisher);
        }

        await context.SaveChangesAsync();
    }
}
