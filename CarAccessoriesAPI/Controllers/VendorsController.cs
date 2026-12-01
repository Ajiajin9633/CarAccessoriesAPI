using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VendorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Vendor>>> GetAll([FromQuery] string? search)
    {
        var query = _context.Vendors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(v => v.Name.ToLower().Contains(s) ||
                                     v.PhoneNumber.Contains(s) ||
                                     (v.ContactPerson != null && v.ContactPerson.ToLower().Contains(s)) ||
                                     (v.GstNumber != null && v.GstNumber.ToLower().Contains(s)));
        }

        var vendors = await query.OrderByDescending(v => v.Id).ToListAsync();
        return Ok(vendors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Vendor>> GetById(int id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null) return NotFound("Vendor not found.");
        return Ok(vendor);
    }

    [HttpPost]
    public async Task<ActionResult<Vendor>> Create([FromBody] CreateVendorDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.PhoneNumber))
        {
            return BadRequest("Vendor name and phone number are required.");
        }

        var vendor = new Vendor
        {
            Name = dto.Name.Trim(),
            ContactPerson = dto.ContactPerson?.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Email = dto.Email?.Trim(),
            Address = dto.Address?.Trim(),
            GstNumber = dto.GstNumber?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVendorDto dto)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null) return NotFound("Vendor not found.");

        vendor.Name = dto.Name.Trim();
        vendor.ContactPerson = dto.ContactPerson?.Trim();
        vendor.PhoneNumber = dto.PhoneNumber.Trim();
        vendor.Email = dto.Email?.Trim();
        vendor.Address = dto.Address?.Trim();
        vendor.GstNumber = dto.GstNumber?.Trim();
        vendor.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return Ok(vendor);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null) return NotFound("Vendor not found.");

        // Check if vendor has purchase orders
        var hasOrders = await _context.PurchaseOrders.AnyAsync(po => po.VendorId == id);
        if (hasOrders)
        {
            vendor.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Vendor has existing orders. Status marked as inactive." });
        }

        _context.Vendors.Remove(vendor);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Vendor deleted successfully." });
    }
}
