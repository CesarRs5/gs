namespace Gamestore.Dtos;

public class RoleRequestDto
{
    public RoleDto Role { get; set; }

    public List<string> Permissions { get; set; }
}
