public interface IAccountService
{
    Task<Response<string>> AddAccountAsync(AccountInsertDto account);
    Task<List<Account>> GetAllAccounts();
    Task<Response<Account?>> GetAccountById(int id);
    Task<Response<string>> DeleteAsync(int accountId);
    Task<Response<string>> UpdateAsync(AccountUpdateDto account);
}