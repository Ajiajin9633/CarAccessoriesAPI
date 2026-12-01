using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PurchaseOrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<PurchaseOrder>>> GetAll([FromQuery] string? status, [FromQuery] int? vendorId)
    {
        var query = _context.PurchaseOrders
            .Include(po => po.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(po => po.Status == status);
        }

        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(po => po.VendorId == vendorId.Value);
        }

        var orders = await query
            .OrderByDescending(po => po.Id)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PurchaseOrder>> GetById(int id)
    {
        var po = await _context.PurchaseOrders
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (po == null) return NotFound("Purchase order not found.");
        return Ok(po);
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseOrder>> Create([FromBody] CreatePurchaseOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
        {
            return BadRequest("Purchase order must have at least one line item.");
        }

        var vendor = await _context.Vendors.FindAsync(dto.VendorId);
        if (vendor == null)
        {
            return BadRequest($"Vendor with ID {dto.VendorId} not found.");
        }

        // Generate sequential PO Number (e.g. PO-20261130-0001)
        var todayPrefix = $"PO-{DateTime.Now:yyyyMMdd}-";
        var countToday = await _context.PurchaseOrders
            .CountAsync(p => p.PoNumber.StartsWith(todayPrefix));
        var poNumber = $"{todayPrefix}{(countToday + 1):D4}";

        decimal subtotal = 0;
        var poItems = new List<PurchaseOrderItem>();

        foreach (var itemDto in dto.Items)
        {
            if (itemDto.Quantity <= 0)
            {
                return BadRequest($"Invalid quantity for item '{itemDto.ItemName}'. Must be at least 1.");
            }

            var lineCost = itemDto.Quantity * itemDto.UnitCostPrice;
            subtotal += lineCost;

            poItems.Add(new PurchaseOrderItem
            {
                ProductId = itemDto.ProductId,
                ItemName = itemDto.ItemName.Trim(),
                ItemType = itemDto.ItemType,
                Quantity = itemDto.Quantity,
                UnitCostPrice = itemDto.UnitCostPrice,
                NewSellingPrice = itemDto.NewSellingPrice,
                TotalCost = lineCost
            });
        }

        var shipping = dto.ShippingCharges;
        var other = dto.OtherCharges;
        var discount = dto.DiscountAmount;
        var totalAmount = Math.Max(0, subtotal + shipping + other - discount);

        var po = new PurchaseOrder
        {
            PoNumber = poNumber,
            VendorId = vendor.Id,
            VendorName = vendor.Name,
            OrderDate = dto.OrderDate,
            ReceivedDate = DateTime.UtcNow,
            Status = "Received",
            Subtotal = subtotal,
            ShippingCharges = shipping,
            OtherCharges = other,
            DiscountAmount = discount,
            TotalAmount = totalAmount,
            Notes = dto.Notes,
            CreatedByStaff = !string.IsNullOrWhiteSpace(dto.StaffName) ? dto.StaffName : "Admin",
            StockAdded = true,
            CreatedAt = DateTime.UtcNow,
            Items = poItems
        };

        _context.PurchaseOrders.Add(po);
        await _context.SaveChangesAsync();

        // AUTOMATIC STOCK & PRICE UPDATES:
        // Automatically increments stock, updates cost price, and updates catalog selling price if specified!
        foreach (var poItem in po.Items)
        {
            if (poItem.ProductId.HasValue)
            {
                var product = await _context.Products.FindAsync(poItem.ProductId.Value);
                if (product != null)
                {
                    product.StockQuantity += poItem.Quantity;
                    // Update latest purchase cost price
                    product.CostPrice = poItem.UnitCostPrice;

                    // If user adjusted or specified a new selling rate in catalog, update it!
                    if (poItem.NewSellingPrice.HasValue && poItem.NewSellingPrice.Value > 0)
                    {
                        product.Price = poItem.NewSellingPrice.Value;
                    }

                    var remarks = $"Stock received via PO {po.PoNumber}. Cost: ₹{poItem.UnitCostPrice:N2}";
                    if (poItem.NewSellingPrice.HasValue && poItem.NewSellingPrice.Value > 0)
                    {
                        remarks += $", Updated Selling Rate: ₹{poItem.NewSellingPrice.Value:N2}";
                    }

                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = product.Id,
                        QuantityChanged = poItem.Quantity,
                        MovementType = "PurchaseOrder",
                        Remarks = remarks,
                        CreatedByStaff = po.CreatedByStaff,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = po.Id }, po);
    }
}
