namespace Gamestore.Dtos;

public class GameUpdateDto
{
    public required string Name { get; set; }

    public required string Key { get; set; }

    public string? Description { get; set; }

    public required Guid Id { get; set; }

    public required int Price { get; set; }

    public required int Discount { get; set; }

    public required int UnitInStock { get; set; }
}
