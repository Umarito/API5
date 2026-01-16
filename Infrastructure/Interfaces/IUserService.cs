public interface IUserService
{
    Task<Response<string>> AddUserAsync(UserInsertDto User);
    Task<List<User>> GetAllUsers();
    Task<Response<User?>> GetUserById(int id);
    Task<Response<string>> DeleteAsync(int UserId);
    Task<Response<string>> UpdateAsync(UserUpdateDto User);
}