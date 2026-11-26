using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CustomersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("lookup")]
    public async Task<ActionResult<CustomerLookupDto>> LookupByPhone([FromQuery] string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return BadRequest("Phone number is required.");
        }

        var cleanPhone = phone.Trim();
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.PhoneNumber == cleanPhone);

        if (customer == null)
        {
            return Ok(new CustomerLookupDto(
                false,
                null,
                "",
                cleanPhone,
                null,
                null,
                null,
                0,
                0,
                null
            ));
        }

        return Ok(new CustomerLookupDto(
            true,
            customer.Id,
            customer.Name,
            customer.PhoneNumber,
            customer.VehicleNumber,
            customer.VehicleModel,
            customer.Address,
            customer.TotalVisits,
            customer.TotalSpent,
            customer.LastVisitAt
        ));
    }

    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetAll([FromQuery] string? search)
    {
        var query = _context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(s) || c.PhoneNumber.Contains(s) || (c.VehicleNumber != null && c.VehicleNumber.ToLower().Contains(s)));
        }

        var list = await query
            .OrderByDescending(c => c.LastVisitAt)
            .Take(100)
            .ToListAsync();

        return Ok(list);
    }
}
