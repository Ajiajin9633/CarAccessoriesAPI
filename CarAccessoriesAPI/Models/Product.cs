using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAccessoriesAPI.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = "Interior"; // "Interior", "Exterior", "Electronics", "Lighting", "Safety", "Used Cars", "Others"

    [MaxLength(50)]
    public string ItemType { get; set; } = "Accessory"; // "Accessory", "UsedCar"

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CostPrice { get; set; }

    public int StockQuantity { get; set; } = 0;

    public int MinStockAlert { get; set; } = 5;

    public string? ImageUrl { get; set; }

    public string? ImageUrlsJson { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Brand { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
