
using Dapper;
using Microsoft.Extensions.Logging;

public class AccountService(ApplicationDBContext applicationDBContext,ILogger<AccountService> logger) : IAccountService
{
    private readonly ILogger<AccountService> _logger = logger;
    private readonly ApplicationDBContext _context = applicationDBContext;
    public async Task<Response<string>> AddAccountAsync(AccountInsertDto accountInsertDto)
    {
        var account = new Account()
        {
            Name = accountInsertDto.Name,
            UserId = accountInsertDto.UserId,
            Balance = accountInsertDto.Balance
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into accounts(name,user_id) values(@name,@userId)";
            var res = await conn.ExecuteAsync(query,new{name = account.Name,userId = account.UserId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't add an account!");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Account added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int accountId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from accounts where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = accountId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while deleting account!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't delete account");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Account deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<Account?>> GetAccountById(int accountId)
    {
        var conn = _context.Connection();
        var query = "select * from accounts where id = @id";
        var res = await conn.QueryFirstOrDefaultAsync<Account>(query,new{id = accountId});
        return new Response<Account?>(System.Net.HttpStatusCode.OK,"The data:",res);
    }

    public async Task<List<Account>> GetAllAccounts()
    {
        var conn = _context.Connection();
        var query = "select * from accounts";
        var res = await conn.QueryAsync<Account>(query);
        return res.ToList();
    }

    public async Task<Response<string>> UpdateAsync(AccountUpdateDto accountUpdateDto)
    {
        var account = new Account()
        {
            Id = accountUpdateDto.Id,
            Name = accountUpdateDto.Name,
            UserId = accountUpdateDto.UserId,
            Balance = accountUpdateDto.Balance
        };
        try
        {
            var conn = _context.Connection();
            var query = "update accounts set name = @name,user_id = @userId where id = @id";
            var res = await conn.ExecuteAsync(query,new{name = account.Name,userId = account.UserId,id = account.Id});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while updating account!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't update account");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Account updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }
}