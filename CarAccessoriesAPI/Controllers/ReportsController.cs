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
    public async Task<ActionResult<DashboardReportDto>> GetDashboardReport()
    {
        var bills = await _context.Bills
            .Include(b => b.Items)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        decimal totalRevenue = bills.Sum(b => b.TotalAmount);
        decimal totalDiscounts = bills.Sum(b => b.DiscountAmount);
        decimal totalGst = bills.Sum(b => b.GstAmount);
        int totalBillsCount = bills.Count;

        var allItems = bills.SelectMany(b => b.Items).ToList();

        decimal accessoriesRev = allItems.Where(i => i.ItemType == "Product" || i.ItemType == "Accessory").Sum(i => i.TotalPrice);
        decimal washRev = allItems.Where(i => i.ItemType == "CarWash").Sum(i => i.TotalPrice);
        decimal carsRev = allItems.Where(i => i.ItemType == "UsedCar").Sum(i => i.TotalPrice);

        var products = await _context.Products.ToListAsync();
        int totalStockUnits = products.Sum(p => p.StockQuantity);
        int lowStockAlertCount = products.Count(p => p.StockQuantity <= p.MinStockAlert);
        int totalCustomers = await _context.Customers.CountAsync();

        // Sales by category
        var salesByCategory = allItems
            .GroupBy(i => i.ItemType)
            .Select(g => new CategorySalesDto(
                g.Key == "Product" || g.Key == "Accessory" ? "Car Accessories" : (g.Key == "CarWash" ? "Car Wash & Detailing" : "Used Cars Sales"),
                g.Sum(x => x.TotalPrice),
                g.Sum(x => x.Quantity)
            ))
            .ToList();

        // Top selling items
        var topSelling = allItems
            .GroupBy(i => i.ItemName)
            .Select(g => new TopSellingItemDto(
                g.Key,
                g.Sum(x => x.Quantity),
                g.Sum(x => x.TotalPrice)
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
                g.Sum(x => x.TotalAmount),
                g.Any() ? Math.Round(g.Sum(x => x.TotalAmount) / g.Count(), 2) : 0
            ))
            .OrderByDescending(s => s.TotalBilled)
            .ToList();

        // Detailed recent bills
        var recentBills = bills
            .Take(100)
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
            staffSales
        ));
    }
}
