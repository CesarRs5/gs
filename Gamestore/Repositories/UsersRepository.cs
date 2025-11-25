using Gamestore.Dtos;
using Gamestore.Exceptions;
using Gamestore.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Repositories;

public class UsersRepository(UserManager<IdentityUser> userManager) : IUsersRepository
{
    public async Task<IdentityUser> AddUserAsync(AddUserRequestDto request)
    {
        var user = await userManager.FindByNameAsync(request.User.Name);
        if (user != null)
        {
            throw new BadRequestException("Username already exists");
        }

        var newUser = new IdentityUser
        {
            UserName = request.User.Name,
        };

        var result = await userManager.CreateAsync(newUser, request.Password);
        return !result.Succeeded ? throw new BadRequestException(result.Errors.ToString()!) : newUser;
    }

    public async Task AddRolesToUser(IdentityUser user, string roleId)
    {
        var result = await userManager.AddToRoleAsync(user, roleId);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.ToString()!);
        }
    }

    public async Task DeleteUserByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new BadRequestException("User not found");
        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException("User not found");
        }
    }

    public async Task<IdentityUser> GetUserByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new BadRequestException("User not found");
        return user;
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await userManager.Users
            .Select(u => new UserResponseDto
            {
                Name = u.UserName!,
                Id = u.Id,
            }).ToListAsync();
        return users;
    }

    public async Task<IdentityUser> UpdateUserAsync(UpdateUserRequestDto request)
    {
        var user = await GetUserByIdAsync(request.User.Id)
            ?? throw new BadRequestException($"User was not found");
        user.UserName = request.User.Name;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.ToString()!);
        }

        if (string.IsNullOrEmpty(request.Password))
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await userManager.ResetPasswordAsync(user, token, request.Password);
            if (!passwordResult.Succeeded)
            {
                throw new BadRequestException(passwordResult.Errors.ToString()!);
            }
        }

        return user;
    }

    public async Task UpdateUserRolesAsync(List<string> roles, IdentityUser user)
    {
        var currentRoles = await userManager.GetRolesAsync(user);
        var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removeResult.Succeeded)
        {
            throw new BadRequestException(removeResult.Errors.ToString()!);
        }

        var addResult = await userManager.AddToRolesAsync(user, roles);
        if (!addResult.Succeeded)
        {
            throw new BadRequestException(addResult.Errors.ToString()!);
        }
    }

    public async Task<List<string>> GetUserRolesAsync(string id)
    {
        var user = await GetUserByIdAsync(id);
        var response = await userManager.GetRolesAsync(user);
        var roles = response.ToList();
        return roles;
    }
}
