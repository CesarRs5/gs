namespace Gamestore.Dtos;

public class NewGenreDto
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public Guid? ParentGenreId { get; set; }
}
