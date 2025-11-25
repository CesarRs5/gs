using Gamestore.Dtos;
using Microsoft.AspNetCore.Identity;

namespace Gamestore.Interfaces;

public interface IRolesRepository
{
    Task AddRoleAsync(string name);

    Task<IdentityRole> GetRoleByIdAsync(string id);

    Task<List<RoleResponseDto>> GetAllRolesAsync();

    Task DeleteRoleAsync(string id);

    Task<bool> RoleExists(string roleId);

    Task<IdentityRole> GetRooleByIdAsync(string id);

    Task<IdentityRole> GetRoleByNameAsync(string name);

    Task<List<string>> GetRolePermissions(string id);

    Task<HashSet<string>> GetAllPermissionsAsync();

    Task AddNewPermissionsAsync(RoleRequestDto request);

    Task UpdateRoleAsync(UpdateRoleRequestDto request);
}
