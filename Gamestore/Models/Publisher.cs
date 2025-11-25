namespace Gamestore.Models;

public class Publisher
{
    public required Guid Id { get; set; }

    public required string CompanyName { get; set; }

    public string? HomePage { get; set; }

    public string? Description { get; set; }

    // Navigation properties
    public List<Game> Games { get; set; } = [];
}