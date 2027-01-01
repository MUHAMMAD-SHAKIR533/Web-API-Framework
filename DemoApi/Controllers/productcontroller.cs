using WebApiFramework.Query;
using DemoApi.Data;
using DemoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ProductsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Pagination, filtering and sorting
    [HttpGet]
    public IActionResult GetAll(
        int page = 1,
        int pageSize = 5,
        string? search = null,
        int? categoryId = null,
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
                Func<IQueryable<Product>, bool, IOrderedQueryable<Product>>>
            {
                ["id"] = (q, d) => d
                    ? q.OrderByDescending(p => p.Id)
                    : q.OrderBy(p => p.Id),

                ["name"] = (q, d) => d
                    ? q.OrderByDescending(p => p.Name)
                    : q.OrderBy(p => p.Name),

                ["price"] = (q, d) => d
                    ? q.OrderByDescending(p => p.Price)
                    : q.OrderBy(p => p.Price)
            };

        var result = _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .ApplyQuery(
                options,
                q => q
                    .Where(p => string.IsNullOrWhiteSpace(search)
                        || p.Name.Contains(search))
                    .Where(p => !categoryId.HasValue
                        || p.CategoryId == categoryId.Value),
                sorters);

        return Ok(new
        {
            result.Page,
            result.PageSize,
            result.TotalRecords,
            result.TotalPages,
            Data = result.Data.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.CategoryId,
                CategoryName = p.Category!.Name
            })
        });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.CategoryId,
                CategoryName = p.Category!.Name
            })
            .FirstOrDefaultAsync();

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductRequest request)
    {
        bool categoryExists = await _db.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!categoryExists)
            return BadRequest("Invalid CategoryId.");

        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            CategoryId = request.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            new
            {
                product.Id,
                product.Name,
                product.Price,
                product.CategoryId
            });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, [FromBody] ProductRequest request)
    {
        var product = await _db.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        bool categoryExists = await _db.Categories
            .AnyAsync(c => c.Id == request.CategoryId);

        if (!categoryExists)
            return BadRequest("Invalid CategoryId.");

        product.Name = request.Name;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            product.Id,
            product.Name,
            product.Price,
            product.CategoryId
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class ProductRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}


