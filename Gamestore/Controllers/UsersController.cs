using Gamestore.Dtos;
using Gamestore.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(IUsersService usersService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> AddUserAsync(AddUserRequestDto request)
    {
        var user = await usersService.AddUserAsync(request);
        return Ok(user);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUserByIdAsync(string id)
    {
        await usersService.DeleteUserById(id);
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetUserByIdAsync(string id)
    {
        var user = await usersService.GetUserById(id);
        return Ok(user);
    }

    [HttpGet]
    public async Task<ActionResult> GetAllUsersAsync()
    {
        var users = await usersService.GetAllUsers();
        return Ok(users);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateUserAsync(UpdateUserRequestDto request)
    {
        await usersService.UpdateUserAsync(request);
        return NoContent();
    }

    [HttpGet("{id}/roles")]
    public async Task<List<RoleResponseDto>> GetUserRolesAsync(string id)
    {
        var roles = await usersService.GetUserRoles(id);
        return roles;
    }
}
