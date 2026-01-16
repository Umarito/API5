public interface ICategoryService
{
    Task<Response<string>> AddCategoryAsync(CategoryInsertDto Category);
    Task<List<Category>> GetAllCategories();
    Task<Response<Category?>> GetCategoryById(int id);
    Task<Response<string>> DeleteAsync(int CategoryId);
    Task<Response<string>> UpdateAsync(CategoryUpdateDto Category);
}