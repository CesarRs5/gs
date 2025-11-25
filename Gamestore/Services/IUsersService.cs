using Gamestore.Dtos;

namespace Gamestore.Services;

public interface IUsersService
{
    Task<string> AddUserAsync(AddUserRequestDto request);

    Task DeleteUserById(string id);

    Task<UserResponseDto> GetUserById(string id);

    Task<List<UserResponseDto>> GetAllUsers();

    Task UpdateUserAsync(UpdateUserRequestDto request);

    Task<List<RoleResponseDto>> GetUserRoles(string id);
}
