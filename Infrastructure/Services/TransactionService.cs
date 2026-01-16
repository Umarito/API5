
using Dapper;
using Microsoft.Extensions.Logging;

public class TransactionService(ApplicationDBContext applicationDBContext,ILogger<TransactionService> logger) : ITransactionService
{
    private readonly ILogger<TransactionService> _logger = logger;
    private readonly ApplicationDBContext _context = applicationDBContext;
    public async Task<Response<string>> Deposit(Transaction transaction)
    {
        try
        {
            var conn = _context.Connection();
            var query = "insert into transactions(category_id,amount,account_id) values(@c_id,@amount,@acc_id);";
            var res = await conn.ExecuteAsync(query,new{c_id = transaction.CategoryId,amount = transaction.Amount,acc_id = transaction.AccountId});
            return res==0
            ? new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Couldn't deposit")
            : new Response<string>(System.Net.HttpStatusCode.OK,"Deposited");
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<string>> WithDraw(Transaction transaction)
    {
        try
        {
            var conn = _context.Connection();
            var query = "insert into transactions(category_id,amount,account_id) values(@c_id,@amount,@acc_id);";
            var res = await conn.ExecuteAsync(query,new{c_id = transaction.CategoryId,amount = transaction.Amount,acc_id = transaction.AccountId});
             return res==0
            ? new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Couldn't deposit")
            : new Response<string>(System.Net.HttpStatusCode.OK,"Deposited");
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }
}