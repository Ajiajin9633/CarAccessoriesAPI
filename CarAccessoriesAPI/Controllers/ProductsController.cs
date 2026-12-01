using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll([FromQuery] string? category, [FromQuery] string? itemType)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category) && category != "All")
        {
            query = query.Where(p => p.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(itemType))
        {
            query = query.Where(p => p.ItemType == itemType);
        }

        var products = await query
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound("Product not found.");
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Category = dto.Category,
            ItemType = dto.ItemType,
            Price = dto.Price,
            CostPrice = dto.CostPrice,
            StockQuantity = dto.StockQuantity,
            MinStockAlert = dto.MinStockAlert,
            Description = dto.Description,
            Brand = dto.Brand,
            ImageUrl = dto.ImageUrl,
            ImageUrlsJson = dto.ImageUrlsJson,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        if (dto.StockQuantity > 0)
        {
            _context.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                QuantityChanged = dto.StockQuantity,
                MovementType = "InitialStock",
                Remarks = "Opening Stock on Creation",
                CreatedByStaff = "Admin"
            });
            await _context.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound("Product not found.");

        product.Name = dto.Name.Trim();
        product.Category = dto.Category;
        product.ItemType = dto.ItemType;
        product.Price = dto.Price;
        product.CostPrice = dto.CostPrice;
        product.StockQuantity = dto.StockQuantity;
        product.MinStockAlert = dto.MinStockAlert;
        product.Description = dto.Description;
        product.Brand = dto.Brand;
        product.ImageUrl = dto.ImageUrl;
        product.ImageUrlsJson = dto.ImageUrlsJson;
        product.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound("Product not found.");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Product deleted successfully." });
    }
}
