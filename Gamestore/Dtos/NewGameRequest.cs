namespace Gamestore.Dtos;

public class NewGameRequest
{
    public required GameDto Game { get; set; }

    public ICollection<Guid>? Genres { get; set; }

    public ICollection<Guid>? Platforms { get; set; }

    public Guid Publisher { get; set; }
}
