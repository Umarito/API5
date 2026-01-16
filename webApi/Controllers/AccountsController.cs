using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/[controller]")]
public class AccountsController(IAccountService AccountService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Account>> GetAccountsAsync()
    {
        return await AccountService.GetAllAccounts();
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(AccountInsertDto Account)
    {
        return await AccountService.AddAccountAsync(Account);
    }

    [HttpGet("{AccountId}")]
    public async Task<Response<Account>> GetAuthorByIdAsync(int AccountId)
    {
        return await AccountService.GetAccountById(AccountId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(AccountUpdateDto Account)
    {
        return await AccountService.UpdateAsync(Account);
    }
    [HttpDelete("{AccountId}")]
    public async Task<Response<string>> DeleteAsync(int AccountId)
    {
        return await AccountService.DeleteAsync(AccountId);
    }
}