using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/[controller]")]
public class TransactionsController(ITransactionService TransactionService) : ControllerBase
{
    
}