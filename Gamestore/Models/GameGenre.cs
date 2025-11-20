namespace Gamestore.Models;

public class GameGenre
{
    public required Guid GameId { get; set; }

    public required Guid GenreId { get; set; }

    // Navigation properties
    public Game? Game { get; set; }

    public Genre? Genre { get; set; }
}
