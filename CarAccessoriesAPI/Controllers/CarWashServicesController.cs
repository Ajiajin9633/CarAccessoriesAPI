using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarWashServicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CarWashServicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CarWashService>>> GetAll([FromQuery] string? vehicleType)
    {
        var query = _context.CarWashServices.AsQueryable();

        if (!string.IsNullOrWhiteSpace(vehicleType) && vehicleType != "All")
        {
            query = query.Where(w => w.VehicleType == vehicleType);
        }

        var list = await query.ToListAsync();
        var services = list
            .OrderBy(w => w.VehicleType)
            .ThenBy(w => w.Price)
            .ToList();

        return Ok(services);
    }

    [HttpPost]
    public async Task<ActionResult<CarWashService>> Create([FromBody] CreateCarWashServiceDto dto)
    {
        var service = new CarWashService
        {
            Name = dto.Name.Trim(),
            VehicleType = dto.VehicleType,
            Price = dto.Price,
            EstimatedDurationMinutes = dto.EstimatedDurationMinutes,
            Description = dto.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.CarWashServices.Add(service);
        await _context.SaveChangesAsync();

        return Ok(service);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCarWashServiceDto dto)
    {
        var service = await _context.CarWashServices.FindAsync(id);
        if (service == null) return NotFound("Car wash service not found.");

        service.Name = dto.Name.Trim();
        service.VehicleType = dto.VehicleType;
        service.Price = dto.Price;
        service.EstimatedDurationMinutes = dto.EstimatedDurationMinutes;
        service.Description = dto.Description;
        service.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return Ok(service);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _context.CarWashServices.FindAsync(id);
        if (service == null) return NotFound("Car wash service not found.");

        _context.CarWashServices.Remove(service);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Service deleted successfully." });
    }
}
