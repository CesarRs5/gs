namespace Gamestore.Models;

public class Genre
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public Guid? ParentGenreId { get; set; }

    // Navigation properties
    public ICollection<GameGenre>? GameGenres { get; set; } = [];

    public Genre? ParentGenre { get; set; }
}
