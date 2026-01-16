using System.Net.NetworkInformation;
using Microsoft.Extensions.Logging;
using Dapper;

public class UserService(ApplicationDBContext applicationDBContext,ILogger<UserService> logger) : IUserService
{
    private readonly ILogger<UserService> _logger = logger;
    private readonly ApplicationDBContext _context = applicationDBContext;
    public async Task<Response<string>> AddUserAsync(UserInsertDto UserInsertDto)
    {
        var User = new User()
        {
            FullName = UserInsertDto.FullName
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into users(fullname) values(@name)";
            var res = await conn.ExecuteAsync(query,new{name = User.FullName});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't add an User!");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "User added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int UserId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from users where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = UserId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while deleting User!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't delete User");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "User deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<User?>> GetUserById(int UserId)
    {
        var conn = _context.Connection();
        var query = "select * from users where id = @id";
        var res = await conn.QueryFirstOrDefaultAsync<User>(query,new{id = UserId});
        return new Response<User?>(System.Net.HttpStatusCode.OK,"The data:",res);
    }

    public async Task<List<User>> GetAllUsers()
    {
        var conn = _context.Connection();
        var query = "select * from users";
        var res = await conn.QueryAsync<User>(query);
        return res.ToList();
    }

    public async Task<Response<string>> UpdateAsync(UserUpdateDto UserUpdateDto)
    {
        var User = new User()
        {
            Id = UserUpdateDto.Id,
            FullName = UserUpdateDto.FullName
        };
        try
        {
            var conn = _context.Connection();
            var query = "update users set fullname = @name where id = @id";
            var res = await conn.ExecuteAsync(query,new{name = User.FullName,id = User.Id});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while updating User!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't update User");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "User updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }
}