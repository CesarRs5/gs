namespace Gamestore.Dtos;

public class UpdateUserRequestDto
{
    public UpdateUserDto User { get; set; }

    public List<string> Roles { get; set; }

    public string Password { get; set; }
}
