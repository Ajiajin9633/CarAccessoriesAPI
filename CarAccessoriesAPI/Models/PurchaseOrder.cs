using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAccessoriesAPI.Models;

public class PurchaseOrder
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string PoNumber { get; set; } = string.Empty;

    public int VendorId { get; set; }
    public Vendor? Vendor { get; set; }

    [MaxLength(200)]
    public string VendorName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? ReceivedDate { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Received"; // "Received" (auto-adds stock), "Pending", "Cancelled"

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingCharges { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal OtherCharges { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [MaxLength(100)]
    public string CreatedByStaff { get; set; } = "Admin";

    public bool StockAdded { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<PurchaseOrderItem> Items { get; set; } = new();
}
