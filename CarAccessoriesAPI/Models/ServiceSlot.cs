using System.ComponentModel.DataAnnotations;

namespace CarAccessoriesAPI.Models;

public class ServiceSlot
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string SlotName { get; set; } = string.Empty; // e.g. "09:00 AM - 10:00 AM"

    [Required]
    [MaxLength(20)]
    public string StartTime { get; set; } = "09:00"; // "09:00"

    [Required]
    [MaxLength(20)]
    public string EndTime { get; set; } = "10:00"; // "10:00"

    public int Capacity { get; set; } = 3; // Maximum simultaneous vehicles / bays

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
