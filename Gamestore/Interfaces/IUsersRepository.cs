using Gamestore.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Gamestore.Interfaces;

public interface IUsersRepository
{
    Task<IdentityUser> AddUserAsync(AddUserRequestDto request);

    Task AddRolesToUser(IdentityUser user, string roleId);

    Task DeleteUserByIdAsync(string id);

    Task<IdentityUser> GetUserByIdAsync(string id);

    Task<List<UserResponseDto>> GetAllUsersAsync();

    Task<IdentityUser> UpdateUserAsync(UpdateUserRequestDto request);

    Task UpdateUserRolesAsync(List<string> roles, IdentityUser user);

    Task<List<string>> GetUserRolesAsync(string id);
}
