using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceSlotsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ServiceSlotsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceSlotDto>>> GetAll()
    {
        var slots = await _context.ServiceSlots
            .OrderBy(s => s.StartTime)
            .Select(s => new ServiceSlotDto(
                s.Id,
                s.SlotName,
                s.StartTime,
                s.EndTime,
                s.Capacity,
                s.IsActive,
                s.CreatedAt
            ))
            .ToListAsync();

        return Ok(slots);
    }

    [HttpGet("availability")]
    public async Task<ActionResult<IEnumerable<SlotAvailabilityDto>>> GetAvailability([FromQuery] string? date)
    {
        DateTime queryDate = DateTime.UtcNow.Date;
        if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, out var parsedDate))
        {
            queryDate = parsedDate.Date;
        }

        var slots = await _context.ServiceSlots
            .Where(s => s.IsActive)
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        var bookings = await _context.ServiceSlotBookings
            .Where(b => b.BookingDate.Date == queryDate && b.Status != "Cancelled")
            .GroupBy(b => b.ServiceSlotId)
            .Select(g => new { SlotId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.SlotId, x => x.Count);

        var result = slots.Select(s =>
        {
            int booked = bookings.TryGetValue(s.Id, out var count) ? count : 0;
            int available = Math.Max(0, s.Capacity - booked);
            return new SlotAvailabilityDto(
                s.Id,
                s.SlotName,
                s.StartTime,
                s.EndTime,
                s.Capacity,
                booked,
                available,
                available > 0,
                s.IsActive
            );
        });

        return Ok(result);
    }

    [HttpGet("bookings")]
    public async Task<ActionResult<IEnumerable<ServiceSlotBookingDto>>> GetBookings([FromQuery] string? date)
    {
        DateTime queryDate = DateTime.UtcNow.Date;
        if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, out var parsedDate))
        {
            queryDate = parsedDate.Date;
        }

        var bookings = await _context.ServiceSlotBookings
            .Include(b => b.ServiceSlot)
            .Include(b => b.Bill)
            .Where(b => b.BookingDate.Date == queryDate)
            .OrderBy(b => b.ServiceSlot != null ? b.ServiceSlot.StartTime : "")
            .ThenBy(b => b.CreatedAt)
            .Select(b => new ServiceSlotBookingDto(
                b.Id,
                b.ServiceSlotId,
                b.ServiceSlot != null ? b.ServiceSlot.SlotName : "Service Slot",
                b.BillId,
                b.Bill != null ? b.Bill.BillNumber : null,
                b.BookingDate,
                b.CustomerName,
                b.CustomerPhone,
                b.VehicleNumber,
                b.ServiceName,
                b.Status,
                b.CreatedAt
            ))
            .ToListAsync();

        return Ok(bookings);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceSlotDto>> Create([FromBody] CreateServiceSlotDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.SlotName))
        {
            return BadRequest("Slot name is required.");
        }

        if (dto.Capacity <= 0)
        {
            return BadRequest("Slot capacity must be at least 1 bay/vehicle.");
        }

        var slot = new ServiceSlot
        {
            SlotName = dto.SlotName.Trim(),
            StartTime = dto.StartTime.Trim(),
            EndTime = dto.EndTime.Trim(),
            Capacity = dto.Capacity,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.ServiceSlots.Add(slot);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = slot.Id }, new ServiceSlotDto(
            slot.Id,
            slot.SlotName,
            slot.StartTime,
            slot.EndTime,
            slot.Capacity,
            slot.IsActive,
            slot.CreatedAt
        ));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ServiceSlotDto>> Update(int id, [FromBody] UpdateServiceSlotDto dto)
    {
        var slot = await _context.ServiceSlots.FindAsync(id);
        if (slot == null) return NotFound("Slot not found.");

        slot.SlotName = dto.SlotName.Trim();
        slot.StartTime = dto.StartTime.Trim();
        slot.EndTime = dto.EndTime.Trim();
        slot.Capacity = Math.Max(1, dto.Capacity);
        slot.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return Ok(new ServiceSlotDto(
            slot.Id,
            slot.SlotName,
            slot.StartTime,
            slot.EndTime,
            slot.Capacity,
            slot.IsActive,
            slot.CreatedAt
        ));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var slot = await _context.ServiceSlots.FindAsync(id);
        if (slot == null) return NotFound("Slot not found.");

        var hasBookings = await _context.ServiceSlotBookings.AnyAsync(b => b.ServiceSlotId == id);
        if (hasBookings)
        {
            // Soft-deactivate if historical bookings exist
            slot.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Slot deactivated because existing bookings reference it." });
        }

        _context.ServiceSlots.Remove(slot);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Slot deleted successfully." });
    }

    [HttpPut("bookings/{id}/status")]
    public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] string status)
    {
        var booking = await _context.ServiceSlotBookings.FindAsync(id);
        if (booking == null) return NotFound("Booking not found.");

        booking.Status = status;
        await _context.SaveChangesAsync();
        return Ok(new { message = $"Booking marked as {status}." });
    }
}
