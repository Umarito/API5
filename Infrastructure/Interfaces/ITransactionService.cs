public interface ITransactionService
{
    Task<Response<string>> WithDraw(Transaction transaction);
    Task<Response<string>> Deposit(Transaction transaction);
}