using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Gamestore.Services;

public class UsersService(
    IUsersRepository usersRepo,
    IRolesRepository rolesRepo) : IUsersService
{
    public async Task<string> AddUserAsync(AddUserRequestDto request)
    {
        var user = await usersRepo.AddUserAsync(request);
        if (request.Roles != null && request.Roles.Count > 0)
        {
            foreach (var roleId in request.Roles)
            {
                if (await rolesRepo.RoleExists(roleId))
                {
                    var role = await rolesRepo.GetRoleByIdAsync(roleId);
                    await usersRepo.AddRolesToUser(user, role.Name.ToString());
                }
            }
        }

        return request.User.Name;
    }

    public async Task DeleteUserById(string id)
    {
        await usersRepo.DeleteUserByIdAsync(id);
    }

    public async Task<UserResponseDto> GetUserById(string id)
    {
        var user = await usersRepo.GetUserByIdAsync(id)
            ?? throw new BadRequestException("User not found");
        var requestedUser = new UserResponseDto
        {
            Id = user.Id,
            Name = user.UserName!,
        };

        return requestedUser;
    }

    public async Task<List<UserResponseDto>> GetAllUsers()
    {
        var users = await usersRepo.GetAllUsersAsync();
        return users;
    }

    public async Task UpdateUserAsync(UpdateUserRequestDto request)
    {
        var user = await usersRepo.UpdateUserAsync(request);
        if (request.Roles != null && request.Roles.Count > 0)
        {
            var roles = new List<IdentityRole>();
            foreach (var role in request.Roles)
            {
                var currentRole = await rolesRepo.GetRoleByIdAsync(role);
                roles.Add(currentRole);
            }

            var roleNames = roles.Select(r => r.Name).ToList();
            await usersRepo.UpdateUserRolesAsync(roleNames!, user);
        }
    }

    public async Task<List<RoleResponseDto>> GetUserRoles(string id)
    {
        var roles = new List<IdentityRole>();
        var roleNames = await usersRepo.GetUserRolesAsync(id);
        foreach (var role in roleNames)
        {
            var currentRole = await rolesRepo.GetRoleByNameAsync(role);
            roles.Add(currentRole);
        }

        var roleResponse = roles.Select(r => new RoleResponseDto
        {
            Name = r.Name!,
            Id = r.Id,
        }).ToList();

        return roleResponse;
    }
}
