using System.ComponentModel.DataAnnotations;

namespace CarAccessoriesAPI.Models;

public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int QuantityChanged { get; set; } // +10, -1

    [MaxLength(50)]
    public string MovementType { get; set; } = "StockIn"; // "StockIn", "Sale", "Adjustment"

    [MaxLength(300)]
    public string? Remarks { get; set; }

    [MaxLength(100)]
    public string? CreatedByStaff { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
