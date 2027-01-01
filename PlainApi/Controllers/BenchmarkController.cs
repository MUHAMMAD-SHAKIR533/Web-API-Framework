using Microsoft.AspNetCore.Mvc;

namespace PlainApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BenchmarkController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Id = 1,
            Name = "Benchmark Product",
            Price = 100,
            CategoryId = 1
        });
    }
}
