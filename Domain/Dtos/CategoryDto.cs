public class CategoryInsertDto
{
    public string? Name{get;set;}
    public string Type{get;set;}=null!;
}
public class CategoryUpdateDto
{
    public int Id{get;set;}
    public string? Name{get;set;}
    public string Type{get;set;}=null!;
}