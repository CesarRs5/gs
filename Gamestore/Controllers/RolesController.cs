using Gamestore.Dtos;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class RolesController(IRolesService rolesService) : ControllerBase
{
    [HttpPost]
    public async Task<RoleRequestDto> AddRoleAsync(RoleRequestDto request)
    {
        await rolesService.AddNewRoleAsync(request);
        return request;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetRoleByIdAsync(string id)
    {
        var role = await rolesService.GetRoleByIdAsync(id);

        return Ok(role);
    }

    [HttpGet]
    public async Task<ActionResult> GetAllRolesAsync()
    {
        var roles = await rolesService.GetAllRolesAsync();

        return Ok(roles);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRoleAsync(string id)
    {
        await rolesService.DeleteRoleAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/permissions")]
    public async Task<List<string>> GetRolePermissionsAsync(string id)
    {
        var permissions = await rolesService.GetRolePermissions(id);
        return permissions;
    }

    [HttpGet("permissions")]
    public async Task<HashSet<string>> GetAllPermissionsAsync()
    {
        var permisssions = await rolesService.GetAllPermissions();
        return permisssions;
    }

    [HttpPut]
    public async Task<ActionResult> UpdateRoleAsync(UpdateRoleRequestDto request)
    {
        await rolesService.UpdateRole(request);
        return NoContent();
    }
}
