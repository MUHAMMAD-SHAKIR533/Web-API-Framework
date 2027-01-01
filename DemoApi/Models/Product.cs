using System.ComponentModel.DataAnnotations;

namespace DemoApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
