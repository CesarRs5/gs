using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;

namespace Gamestore.Services;

public class RolesService(IRolesRepository rolesRepo) : IRolesService
{
    public async Task AddNewRoleAsync(RoleRequestDto request)
    {
        await rolesRepo.AddRoleAsync(request.Role.Name);
        if (request.Permissions != null && request.Permissions.Count > 0)
        {
            await rolesRepo.AddNewPermissionsAsync(request);
        }
    }

    public async Task<RoleResponseDto> GetRoleByIdAsync(string id)
    {
        var result = await rolesRepo.GetRoleByIdAsync(id)
            ?? throw new BadRequestException("Role not found");

        var role = new RoleResponseDto
        {
            Id = id,
            Name = result.Name!,
        };

        return role;
    }

    public async Task<List<RoleResponseDto>> GetAllRolesAsync()
    {
        var roles = await rolesRepo.GetAllRolesAsync();
        return roles;
    }

    public async Task DeleteRoleAsync(string id)
    {
        await rolesRepo.DeleteRoleAsync(id);
    }

    public async Task<List<string>> GetRolePermissions(string id)
    {
        var permissions = await rolesRepo.GetRolePermissions(id);
        return permissions;
    }

    public async Task<HashSet<string>> GetAllPermissions()
    {
        var allPermissions = await rolesRepo.GetAllPermissionsAsync();
        return allPermissions;
    }

    public async Task UpdateRole(UpdateRoleRequestDto request)
    {
        await rolesRepo.UpdateRoleAsync(request);
    }
}
