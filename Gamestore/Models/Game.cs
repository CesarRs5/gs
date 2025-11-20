using System.Text.Json.Serialization;

namespace Gamestore.Models;

public class Game
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Key { get; set; }

    public string? Description { get; set; }

    public required double Price { get; set; }

    public required int UnitInStock { get; set; }

    public required int Discount { get; set; }

    public required Guid PublisherId { get; set; }

    public required DateTime CreatedAt { get; set; } = DateTime.Now;

    public required int ViewsCount { get; set; }

    // Navigation properties
    [JsonIgnore]
    public ICollection<GameGenre>? GameGenres { get; set; } = [];

    [JsonIgnore]
    public ICollection<GamePlatform>? GamePlatforms { get; set; } = [];

    public Publisher Publisher { get; set; }

    [JsonIgnore]
    public List<OrderGame>? OrderGames { get; set; } = [];

    public List<Comment>? Comments { get; set; } = [];
}