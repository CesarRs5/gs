namespace Gamestore.Models;

public class GamePlatform
{
    public required Guid GameId { get; set; }

    public required Guid PlatformId { get; set; }

    // Navigation properties
    public Game? Game { get; set; }

    public Platform? Platform { get; set; }
}
