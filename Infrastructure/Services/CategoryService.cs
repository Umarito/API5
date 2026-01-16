using System.Net.NetworkInformation;
using Microsoft.Extensions.Logging;
using Dapper;

public class CategoryService(ApplicationDBContext applicationDBContext,ILogger<CategoryService> logger) : ICategoryService
{
    private readonly ILogger<CategoryService> _logger = logger;
    private readonly ApplicationDBContext _context = applicationDBContext;
    public async Task<Response<string>> AddCategoryAsync(CategoryInsertDto CategoryInsertDto)
    {
        var Category = new Category()
        {
            Name = CategoryInsertDto.Name,
            Type = CategoryInsertDto.Type
        };
        try
        {
            var conn = _context.Connection();
            var query = "insert into categories(name,category_type) values(@name,@type)";
            var res = await conn.ExecuteAsync(query,new{name = Category.Name,type = Category.Type});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't add an Category!");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Category added successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int CategoryId)
    {
        try
        {
            var conn = _context.Connection();
            var query = "delete from categories where id = @id";
            var res = await conn.ExecuteAsync(query,new{id = CategoryId});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while deleting Category!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't delete Category");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Category deleted successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }

    public async Task<Response<Category?>> GetCategoryById(int CategoryId)
    {
        var conn = _context.Connection();
        var query = "select * from categories where id = @id";
        var res = await conn.QueryFirstOrDefaultAsync<Category>(query,new{id = CategoryId});
        return new Response<Category?>(System.Net.HttpStatusCode.OK,"The data:",res);
    }

    public async Task<List<Category>> GetAllCategories()
    {
        var conn = _context.Connection();
        var query = "select * from categories";
        var res = await conn.QueryAsync<Category>(query);
        return res.ToList();
    }

    public async Task<Response<string>> UpdateAsync(CategoryUpdateDto CategoryUpdateDto)
    {
        var Category = new Category()
        {
            Id = CategoryUpdateDto.Id,
            Name = CategoryUpdateDto.Name,
            Type = CategoryUpdateDto.Type
        };
        try
        {
            var conn = _context.Connection();
            var query = "update categories set name = @name,category_type = @type where id = @id";
            var res = await conn.ExecuteAsync(query,new{name = Category.Name,type = Category.Type,id = Category.Id});
            if(res == 0)
            {
                _logger.LogWarning("Something went wrong while updating Category!");
                return new Response<string>(System.Net.HttpStatusCode.InternalServerError, "Can't update Category");
            }
            else
            {
                _logger.LogInformation("Nothing went wrong");
                return new Response<string>(System.Net.HttpStatusCode.OK, "Category updated successfully");
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex.Message);
            return new Response<string>(System.Net.HttpStatusCode.InternalServerError,"Interval Server Error");
        }
    }
}