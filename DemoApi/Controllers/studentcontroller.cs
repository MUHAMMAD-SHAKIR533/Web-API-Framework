
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace DemoApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStudents()
    {
        var students = new[]
        {
            new
            {
                Id = 1,
                Name = "Ali",
                Department = "Information Technology",
                Semester = 5
            },
            new
            {
                Id = 2,
                Name = "Ahmed",
                Department = "Computer Science",
                Semester = 4
            },
            new
            {
                Id = 3,
                Name = "Sara",
                Department = "Software Engineering",
                Semester = 6
            }
        };

        return Ok(students);
    }
}
