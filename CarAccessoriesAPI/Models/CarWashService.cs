using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarAccessoriesAPI.Models;

public class CarWashService
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty; // e.g. "Foam Wash & Interior Vacuum"

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(50)]
    public string VehicleType { get; set; } = "Hatchback"; // "Hatchback", "Sedan", "SUV/MUV", "Luxury"

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } // INR rate

    public int EstimatedDurationMinutes { get; set; } = 45;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
