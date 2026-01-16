using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Exam11.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService UsersService ) : ControllerBase
{
    [HttpGet]
    public async Task<List<User>> GetUsersAsync()
    {
        return await UsersService.GetAllUsers();
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(UserInsertDto User)
    {
        return await UsersService.AddUserAsync(User);
    }

    [HttpGet("{UsersId}")]
    public async Task<Response<User>> GetUsersByIdAsync(int UsersId)
    {
        return await UsersService.GetUserById(UsersId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(UserUpdateDto User)
    {
        return await UsersService.UpdateAsync(User);
    }
    [HttpDelete("{UsersId}")]
    public async Task<Response<string>> DeleteAsync(int UsersId)
    {
        return await UsersService.DeleteAsync(UsersId);
    }
}