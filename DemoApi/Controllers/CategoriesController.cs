using WebApiFramework.Query;
using DemoApi.Data;
using DemoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CategoriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Reusable pagination, filtering and sorting through framework query engine
    [HttpGet]
    public IActionResult GetAll(
        int page = 1,
        int pageSize = 5,
        string? search = null,
        string sortBy = "id",
        string order = "asc")
    {
        var options = new QueryOptions
        {
            Page = page,
            PageSize = pageSize,
            SortBy = sortBy,
            Descending = order.Equals(
                "desc", StringComparison.OrdinalIgnoreCase)
        };

        var sorters =
            new Dictionary<string,
                Func<IQueryable<Category>, bool, IOrderedQueryable<Category>>>
            {
                ["id"] = (q, d) => d
                    ? q.OrderByDescending(c => c.Id)
                    : q.OrderBy(c => c.Id),

                ["name"] = (q, d) => d
                    ? q.OrderByDescending(c => c.Name)
                    : q.OrderBy(c => c.Name)
            };

        var result = _db.Categories
            .AsNoTracking()
            .ApplyQuery(
                options,
                q => q.Where(c =>
                    string.IsNullOrWhiteSpace(search) ||
                    c.Name.Contains(search)),
                sorters);

        return Ok(new
        {
            result.Page,
            result.PageSize,
            result.TotalRecords,
            result.TotalPages,
            Data = result.Data.Select(c => new
            {
                c.Id,
                c.Name,
                ProductCount = c.Products.Count
            })
        });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _db.Categories
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Name,
                ProductCount = c.Products.Count
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound();

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = category.Id },
            new { category.Id, category.Name });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, CategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);

        if (category == null)
            return NotFound();

        category.Name = request.Name;

        await _db.SaveChangesAsync();

        return Ok(new { category.Id, category.Name });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        if (category.Products.Any())
            return Conflict("Delete or move the category's products first.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class CategoryRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;
}

