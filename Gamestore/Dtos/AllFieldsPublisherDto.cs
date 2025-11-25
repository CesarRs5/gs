namespace Gamestore.Dtos;

public class AllFieldsPublisherDto
{
    public required Guid Id { get; set; }

    public required string CompanyName { get; set; }

    public string? HomePage { get; set; }

    public string? Description { get; set; }
}
