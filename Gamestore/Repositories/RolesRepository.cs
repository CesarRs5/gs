using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class RolesRepository(RoleManager<IdentityRole> roleManager) : IRolesRepository
{
    public async Task AddRoleAsync(string name)
    {
        IdentityResult result;
        if (!await roleManager.RoleExistsAsync(name))
        {
            result = await roleManager.CreateAsync(new IdentityRole(name));
            if (!result.Succeeded)
            {
                throw new BadRequestException("bad request");
            }
        }
    }

    public async Task<IdentityRole> GetRoleByIdAsync(string id)
    {
        var role = await roleManager.FindByIdAsync(id);
        return role;
    }

    public async Task<List<RoleResponseDto>> GetAllRolesAsync()
    {
        var roles = await roleManager.Roles
            .Select(r => new RoleResponseDto
            {
                Id = r.Id,
                Name = r.Name!,
            }).ToListAsync();
        return roles;
    }

    public async Task DeleteRoleAsync(string id)
    {
        var role = await GetRoleByIdAsync(id) ?? throw new BadRequestException("role not found");
        var result = await roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Error deleting role: {errors}");
        }
    }

    public async Task<bool> RoleExists(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        return role != null;
    }

    public async Task<IdentityRole> GetRooleByIdAsync(string id)
    {
        var role = await roleManager.Roles.Where(r => r.Id == id).SingleOrDefaultAsync();
        return role ?? throw new BadRequestException("Role does not exist");
    }

    public async Task<IdentityRole> GetRoleByNameAsync(string name)
    {
        var role = await roleManager.FindByNameAsync(name)
            ?? throw new BadRequestException("Role not found");
        return role;
    }

    public async Task<List<string>> GetRolePermissions(string id)
    {
        var role = await GetRoleByIdAsync(id) ?? throw new BadRequestException("Role not found");
        var permissions = await roleManager.GetClaimsAsync(role);
        var permissionNames = permissions.Select(p => p.Value).ToList();
        return permissionNames;
    }

    public async Task<HashSet<string>> GetAllPermissionsAsync()
    {
        var roles = await GetAllFullRolesAsync();
        var allPermissions = new HashSet<string>();
        foreach (var role in roles)
        {
            var claims = await roleManager.GetClaimsAsync(role);
            foreach (var claim in claims)
            {
                if (claim.Type == "permission")
                {
                    allPermissions.Add(claim.Value);
                }
            }
        }

        return allPermissions;
    }

    public async Task AddNewPermissionsAsync(RoleRequestDto request)
    {
        var role = await GetRoleByNameAsync(request.Role.Name);
        var rolePermissions = await roleManager.GetClaimsAsync(role);
        var rolePermissionsNames = rolePermissions.Select(p => p.Value).ToList();
        foreach (var permission in request.Permissions)
        {
            if (!rolePermissionsNames.Contains(permission))
            {
                await roleManager.AddClaimAsync(
                    role, new System.Security.Claims.Claim("permissions", permission));
            }
        }
    }

    public async Task UpdateRoleAsync(UpdateRoleRequestDto request)
    {
        var role = await roleManager.FindByIdAsync(request.Role.Id)
            ?? throw new BadRequestException("Role not found");

        role.Name = request.Role.Name;
        var roleClaims = await roleManager.GetClaimsAsync(role);
        foreach (var claim in roleClaims.Where(c => c.Type == "permission"))
        {
            await roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var claim in request.Permissions)
        {
            await roleManager.AddClaimAsync(role, new System.Security.Claims.Claim("permission", claim));
        }
    }

    private async Task<List<IdentityRole>> GetAllFullRolesAsync()
    {
        var roles = await roleManager.Roles.ToListAsync();
        return roles;
    }
}
