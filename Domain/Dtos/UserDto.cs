using System.ComponentModel.DataAnnotations;

public class UserInsertDto
{
    [Required(ErrorMessage = "Ypu need to type in your name!")]
    public string? FullName{get;set;}
}
public class UserUpdateDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}
}