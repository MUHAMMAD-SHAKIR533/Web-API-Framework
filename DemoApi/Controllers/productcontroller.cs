
using Microsoft.AspNetCore.Mvc;

namespace DemoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 150000
            },
            new
            {
                Id = 2,
                Name = "Keyboard",
                Price = 5000
            },
            new
            {
                Id = 3,
                Name = "Mouse",
                Price = 2500
            }
        };

        return Ok(products);
    }
}
