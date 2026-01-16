public class AccountInsertDto
{
    public string? Name{get;set;}
    public int UserId{get;set;}
    public decimal Balance{get;set;}
}
public class AccountUpdateDto
{
    public int Id{get;set;}
    public string? Name{get;set;}
    public int UserId{get;set;}
    public decimal Balance{get;set;}
}