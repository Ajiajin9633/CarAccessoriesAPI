using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardReportDto>> GetDashboardReport(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? paymentMode = null,
        [FromQuery] string? staffName = null,
        [FromQuery] string? search = null)
    {
        var availableStaff = await _context.Bills
            .Select(b => string.IsNullOrWhiteSpace(b.StaffName) ? "Staff" : b.StaffName)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        var query = _context.Bills
            .Include(b => b.Items)
            .AsQueryable();

        if (startDate.HasValue)
        {
            var startUtc = startDate.Value.Kind == DateTimeKind.Utc
                ? startDate.Value
                : startDate.Value.ToUniversalTime();
            query = query.Where(b => b.CreatedAt >= startUtc);
        }

        if (endDate.HasValue)
        {
            var endUtc = endDate.Value.Kind == DateTimeKind.Utc
                ? endDate.Value
                : endDate.Value.ToUniversalTime();
            query = query.Where(b => b.CreatedAt <= endUtc);
        }

        if (!string.IsNullOrWhiteSpace(paymentMode) && !string.Equals(paymentMode, "All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(b => b.PaymentMode == paymentMode);
        }

        if (!string.IsNullOrWhiteSpace(staffName) && !string.Equals(staffName, "All", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(staffName, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(b => string.IsNullOrWhiteSpace(b.StaffName) || b.StaffName == "Staff");
            }
            else
            {
                query = query.Where(b => b.StaffName == staffName);
            }
        }

        var bills = await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            bills = bills.Where(b =>
                b.BillNumber.ToLowerInvariant().Contains(term) ||
                b.CustomerName.ToLowerInvariant().Contains(term) ||
                b.CustomerPhone.Contains(term) ||
                (!string.IsNullOrEmpty(b.VehicleNumber) && b.VehicleNumber.ToLowerInvariant().Contains(term))
            ).ToList();
        }

        decimal totalRevenue = Math.Round(bills.Sum(b => b.TotalAmount), 0, MidpointRounding.AwayFromZero);
        decimal totalDiscounts = Math.Round(bills.Sum(b => b.DiscountAmount), 0, MidpointRounding.AwayFromZero);
        decimal totalGst = Math.Round(bills.Sum(b => b.GstAmount), 0, MidpointRounding.AwayFromZero);
        int totalBillsCount = bills.Count;

        var allItems = bills.SelectMany(b => b.Items).ToList();

        decimal accessoriesRev = Math.Round(allItems.Where(i => i.ItemType == "Product" || i.ItemType == "Accessory").Sum(i => i.TotalPrice), 0, MidpointRounding.AwayFromZero);
        decimal washRev = Math.Round(allItems.Where(i => i.ItemType == "CarWash").Sum(i => i.TotalPrice), 0, MidpointRounding.AwayFromZero);
        decimal carsRev = Math.Round(allItems.Where(i => i.ItemType == "UsedCar").Sum(i => i.TotalPrice), 0, MidpointRounding.AwayFromZero);

        var products = await _context.Products.ToListAsync();
        int totalStockUnits = products.Sum(p => p.StockQuantity);
        int lowStockAlertCount = products.Count(p => p.StockQuantity <= p.MinStockAlert);
        int totalCustomers = await _context.Customers.CountAsync();

        // Sales by category
        var salesByCategory = allItems
            .GroupBy(i => i.ItemType)
            .Select(g => new CategorySalesDto(
                g.Key == "Product" || g.Key == "Accessory" ? "Car Accessories" : (g.Key == "CarWash" ? "Car Wash & Detailing" : "Used Cars Sales"),
                Math.Round(g.Sum(x => x.TotalPrice), 0, MidpointRounding.AwayFromZero),
                g.Sum(x => x.Quantity)
            ))
            .ToList();

        // Top selling items
        var topSelling = allItems
            .GroupBy(i => i.ItemName)
            .Select(g => new TopSellingItemDto(
                g.Key,
                g.Sum(x => x.Quantity),
                Math.Round(g.Sum(x => x.TotalPrice), 0, MidpointRounding.AwayFromZero)
            ))
            .OrderByDescending(x => x.QuantitySold)
            .Take(8)
            .ToList();

        // Staff billing breakdown
        var staffSales = bills
            .GroupBy(b => string.IsNullOrWhiteSpace(b.StaffName) ? "General Staff" : b.StaffName)
            .Select(g => new StaffSalesSummaryDto(
                g.Key,
                g.Count(),
                Math.Round(g.Sum(x => x.TotalAmount), 0, MidpointRounding.AwayFromZero),
                g.Any() ? Math.Round(g.Sum(x => x.TotalAmount) / g.Count(), 0, MidpointRounding.AwayFromZero) : 0
            ))
            .OrderByDescending(s => s.TotalBilled)
            .ToList();

        // Detailed recent bills
        var recentBills = bills
            .Take(200)
            .Select(b => new RecentBillSummaryDto(
                b.Id,
                b.BillNumber,
                b.CustomerName,
                b.CustomerPhone,
                b.VehicleNumber,
                b.CustomerAddress,
                string.IsNullOrWhiteSpace(b.StaffName) ? "Staff" : b.StaffName,
                b.SubTotal,
                b.DiscountAmount,
                b.GstAmount,
                b.TotalAmount,
                b.PaymentMode,
                b.CreatedAt,
                b.Items.Count,
                b.ServiceSlotName,
                b.ServiceBookingDate
            ))
            .ToList();

        return Ok(new DashboardReportDto(
            totalRevenue,
            totalBillsCount,
            accessoriesRev,
            washRev,
            carsRev,
            totalStockUnits,
            lowStockAlertCount,
            totalDiscounts,
            totalGst,
            totalCustomers,
            salesByCategory,
            topSelling,
            recentBills,
            staffSales,
            availableStaff
        ));
    }
}
