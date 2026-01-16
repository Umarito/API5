public class TransactionInsertDto
{
    public int CategoryId{get;set;}
    public decimal Amount{get;set;}
    public string Description{get;set;}=null!;
    public int AccountId{get;set;}
}
public class TransactionUpdateDto
{
    public int Id{get;set;}
    public int CategoryId{get;set;}
    public decimal Amount{get;set;}
    public string Description{get;set;}=null!;
    public int AccountId{get;set;}
}