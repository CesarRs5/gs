using Gamestore.Dtos;

namespace Gamestore.Services;

public interface IRolesService
{
    Task AddNewRoleAsync(RoleRequestDto request);

    Task<RoleResponseDto> GetRoleByIdAsync(string id);

    Task<List<RoleResponseDto>> GetAllRolesAsync();

    Task DeleteRoleAsync(string id);

    Task<List<string>> GetRolePermissions(string id);

    Task<HashSet<string>> GetAllPermissions();

    Task UpdateRole(UpdateRoleRequestDto request);
}
