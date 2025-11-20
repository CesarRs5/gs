namespace Gamestore.Dtos;

public class UpdateGameRequestDto
{
    public required GameUpdateDto Game { get; set; }

    public ICollection<Guid>? Genres { get; set; }

    public ICollection<Guid>? Platforms { get; set; }

    public Guid Publisher { get; set; }
}
