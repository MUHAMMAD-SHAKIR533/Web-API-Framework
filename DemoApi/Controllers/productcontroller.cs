using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> products =
    [
        new Product(1, "Laptop", 150000),
        new Product(2, "Keyboard", 5000),
        new Product(3, "Mouse", 2500),
        new Product(4, "Monitor", 45000),
        new Product(5, "Headphones", 8000),
        new Product(6, "Mobile", 85000),
        new Product(7, "Tablet", 55000),
        new Product(8, "Printer", 30000),
        new Product(9, "Webcam", 6000),
        new Product(10, "Speaker", 4000)
    ];

    // Pagination + Filtering + Sorting
    [HttpGet]
    public IActionResult GetProducts(
        int page = 1,
        int pageSize = 5,
        string? search = null,
        string sortBy = "id",
        string order = "asc")
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest("Invalid page or pageSize.");

        var query = products.AsQueryable();

        // Filtering
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Sorting
        query = sortBy.ToLower() switch
        {
            "name" => order.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),

            "price" => order.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

            _ => order.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Id)
                : query.OrderBy(p => p.Id)
        };

        int totalRecords = query.Count();

        // Pagination
        var result = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = result
        });
    }

    // Performance Comparison
    [HttpGet("performance")]
    public IActionResult ComparePerformance()
    {
        var stopwatch = Stopwatch.StartNew();

        var allProducts = products.ToList();

        stopwatch.Stop();
        long fullDataTime = stopwatch.ElapsedTicks;

        stopwatch.Restart();

        var paginatedProducts = products
            .Skip(0)
            .Take(5)
            .ToList();

        stopwatch.Stop();
        long paginatedTime = stopwatch.ElapsedTicks;

        return Ok(new
        {
            TotalProducts = allProducts.Count,
            FullDataRecords = allProducts.Count,
            PaginatedRecords = paginatedProducts.Count,
            FullDataTimeTicks = fullDataTime,
            PaginatedTimeTicks = paginatedTime
        });
    }
}

public record Product(int Id, string Name, decimal Price);