namespace Gamestore.Models;

public class Platform
{
    public required Guid Id { get; set; }

    public required string Type { get; set; }

    // Navigation properties
    public ICollection<GamePlatform>? GamePlatforms { get; set; } = [];
}
