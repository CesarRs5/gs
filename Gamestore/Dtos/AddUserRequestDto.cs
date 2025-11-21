namespace Gamestore.Dtos;

public class AddUserRequestDto
{
    public UserDto User { get; set; }

    public required List<string> Roles { get; set; }

    public required string Password { get; set; }
}
