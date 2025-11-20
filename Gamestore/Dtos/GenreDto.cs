namespace Gamestore.Dtos;

public class GenreDto
{
    public required string Name { get; set; }

    public Guid? ParentGenreId { get; set; }
}
