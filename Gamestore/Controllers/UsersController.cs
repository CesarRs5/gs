using Gamestore.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    [HttpPost]
    public AddUserRequestDto AddUserAsync(AddUserRequestDto request)
    {
        return request;
    }
}
