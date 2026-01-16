public class Transaction:BaseEntity
{
    public int CategoryId{get;set;}
    public decimal Amount{get;set;}
    public string Description{get;set;}=null!;
    public int AccountId{get;set;}
}