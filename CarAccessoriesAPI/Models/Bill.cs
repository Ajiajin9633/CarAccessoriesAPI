using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAccessoriesAPI.Models;

public class Bill
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string BillNumber { get; set; } = string.Empty;

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required]
    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string CustomerPhone { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? VehicleNumber { get; set; }

    [MaxLength(300)]
    public string? CustomerAddress { get; set; }

    public int? ServiceSlotId { get; set; }
    [MaxLength(100)]
    public string? ServiceSlotName { get; set; }
    public DateTime? ServiceBookingDate { get; set; }

    public string? StaffId { get; set; }
    public string StaffName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercentage { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Column(TypeName = "decimal(5,2)")]
    public decimal GstPercentage { get; set; } = 18;

    [Column(TypeName = "decimal(18,2)")]
    public decimal GstAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(50)]
    public string PaymentMode { get; set; } = "Cash";

    [MaxLength(50)]
    public string PaymentStatus { get; set; } = "Paid";

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<BillItem> Items { get; set; } = new();
}
