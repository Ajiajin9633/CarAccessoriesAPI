using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InventoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetInventory()
    {
        var items = await _context.Products
            .OrderBy(p => p.StockQuantity <= p.MinStockAlert ? 0 : 1)
            .ThenBy(p => p.StockQuantity)
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("stock-in")]
    public async Task<IActionResult> AddStock([FromBody] UpdateStockDto dto)
    {
        if (dto.QuantityToAdd <= 0)
        {
            return BadRequest("Quantity to add must be greater than zero.");
        }

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null) return NotFound("Product not found.");

        product.StockQuantity += dto.QuantityToAdd;

        var movement = new StockMovement
        {
            ProductId = product.Id,
            QuantityChanged = dto.QuantityToAdd,
            MovementType = "StockIn",
            Remarks = string.IsNullOrWhiteSpace(dto.Remarks) ? "Stock Replenishment" : dto.Remarks.Trim(),
            CreatedByStaff = "Admin"
        };

        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            productId = product.Id,
            productName = product.Name,
            newStock = product.StockQuantity,
            message = $"Successfully added {dto.QuantityToAdd} units. Current stock: {product.StockQuantity}"
        });
    }

    [HttpGet("movements")]
    public async Task<ActionResult<List<StockMovement>>> GetStockMovements([FromQuery] int limit = 50)
    {
        var movements = await _context.StockMovements
            .Include(m => m.Product)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync();

        return Ok(movements);
    }
}
