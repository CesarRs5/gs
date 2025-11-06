namespace Gamestore.Dtos;

public class GameResponseDto
{
    public required Guid Id { get; set; }

    public string? Description { get; set; }

    public required string Key { get; set; }

    public required string Name { get; set; }

    public required double Price { get; set; }

    public required int Discount { get; set; }

    public required int UnitInStock { get; set; }
}
