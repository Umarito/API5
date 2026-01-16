using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/[controller]")]
public class CategoryController(ICategoryService CategoryService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Category>> GetCategoryAsync()
    {
        return await CategoryService.GetAllCategories();
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(CategoryInsertDto Category)
    {
        return await CategoryService.AddCategoryAsync(Category);
    }

    [HttpGet("{CategoryId}")]
    public async Task<Response<Category>> GetCategoryByIdAsync(int CategoryId)
    {
        return await CategoryService.GetCategoryById(CategoryId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(CategoryUpdateDto Category)
    {
        return await CategoryService.UpdateAsync(Category);
    }
    [HttpDelete("{CategoryId}")]
    public async Task<Response<string>> DeleteAsync(int CategoryId)
    {
        return await CategoryService.DeleteAsync(CategoryId);
    }
}