namespace Gamestore.Dtos;

public class PagedGameResponseDto
{
    public List<GameResponseDto> Games { get; set; }

    public int TotalPages { get; set; }

    public int CurrentPage { get; set; }
}
