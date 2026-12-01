using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CarAccessoriesAPI.Models;

public class ServiceSlotBooking
{
    public int Id { get; set; }

    public int ServiceSlotId { get; set; }
    public ServiceSlot? ServiceSlot { get; set; }

    public int? BillId { get; set; }
    [JsonIgnore]
    public Bill? Bill { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow.Date;

    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string CustomerPhone { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? VehicleNumber { get; set; }

    [MaxLength(200)]
    public string ServiceName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Booked"; // "Booked", "InProgress", "Completed", "Cancelled"

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
