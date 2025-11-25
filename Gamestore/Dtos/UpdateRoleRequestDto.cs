namespace Gamestore.Dtos;

public class UpdateRoleRequestDto
{
    public UpdateRoleDto Role { get; set; }

    public List<string> Permissions { get; set; }
}
