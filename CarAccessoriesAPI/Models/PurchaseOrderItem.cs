using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CarAccessoriesAPI.Models;

public class PurchaseOrderItem
{
    public int Id { get; set; }

    public int PurchaseOrderId { get; set; }

    [JsonIgnore]
    public PurchaseOrder? PurchaseOrder { get; set; }

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ItemType { get; set; } = "Accessory"; // "Accessory" or "UsedCar"

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCostPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? NewSellingPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }
}
