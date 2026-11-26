using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CarAccessoriesAPI.Models;

public class BillItem
{
    public int Id { get; set; }

    public int BillId { get; set; }
    [JsonIgnore]
    public Bill? Bill { get; set; }

    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    public int? CarWashServiceId { get; set; }
    public CarWashService? CarWashService { get; set; }

    [MaxLength(50)]
    public string ItemType { get; set; } = "Product"; // "Product", "CarWash", "UsedCar"

    [Required]
    [MaxLength(200)]
    public string ItemName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
}
