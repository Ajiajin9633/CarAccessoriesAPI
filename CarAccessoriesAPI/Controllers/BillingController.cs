using CarAccessoriesAPI.Data;
using CarAccessoriesAPI.DTOs;
using CarAccessoriesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarAccessoriesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BillingController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bill>>> GetBills([FromQuery] int limit = 100)
    {
        var bills = await _context.Bills
            .Include(b => b.Items)
            .OrderByDescending(b => b.CreatedAt)
            .Take(limit)
            .ToListAsync();

        return Ok(bills);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bill>> GetBillById(int id)
    {
        var bill = await _context.Bills
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bill == null) return NotFound("Bill not found.");
        return Ok(bill);
    }

    [HttpPost]
    public async Task<ActionResult<Bill>> CreateBill([FromBody] CreateBillDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
        {
            return BadRequest("Cannot generate an empty bill. At least one item or service is required.");
        }

        decimal subTotal = 0;
        var billItems = new List<BillItem>();

        foreach (var itemDto in dto.Items)
        {
            decimal unitPrice = itemDto.UnitPrice;
            string itemName = itemDto.ItemName;

            if (itemDto.ProductId.HasValue)
            {
                var product = await _context.Products.FindAsync(itemDto.ProductId.Value);
                if (product != null)
                {
                    // Strict Stock Validation: Staff cannot bill if stock is zero or insufficient
                    if (product.StockQuantity <= 0)
                    {
                        return BadRequest($"Cannot generate bill: '{product.Name}' is out of stock (0 available).");
                    }

                    if (product.StockQuantity < itemDto.Quantity)
                    {
                        return BadRequest($"Cannot generate bill: '{product.Name}' has insufficient stock. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}.");
                    }

                    unitPrice = product.Price;
                    itemName = product.Name;
                    product.StockQuantity -= itemDto.Quantity;

                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = product.Id,
                        QuantityChanged = -itemDto.Quantity,
                        MovementType = "Sale",
                        Remarks = $"Billed to {dto.CustomerName} ({dto.CustomerPhone})",
                        CreatedByStaff = !string.IsNullOrWhiteSpace(dto.StaffName) ? dto.StaffName : "Staff"
                    });
                }
            }
            else if (itemDto.CarWashServiceId.HasValue)
            {
                var wash = await _context.CarWashServices.FindAsync(itemDto.CarWashServiceId.Value);
                if (wash != null)
                {
                    unitPrice = wash.Price;
                    itemName = $"{wash.Name} ({wash.VehicleType})";
                }
            }

            var lineTotal = unitPrice * itemDto.Quantity;
            subTotal += lineTotal;

            billItems.Add(new BillItem
            {
                ProductId = itemDto.ProductId,
                CarWashServiceId = itemDto.CarWashServiceId,
                ItemType = itemDto.ItemType,
                ItemName = itemName,
                UnitPrice = unitPrice,
                Quantity = itemDto.Quantity,
                TotalPrice = lineTotal
            });
        }

        var discountAmount = Math.Round(subTotal * (dto.DiscountPercentage / 100m), 2);
        var amountAfterDiscount = subTotal - discountAmount;
        var gstPercentage = dto.GstPercentage > 0 ? dto.GstPercentage : 18m;
        var gstAmount = Math.Round(amountAfterDiscount * (gstPercentage / 100m), 2);
        var totalAmount = amountAfterDiscount + gstAmount;

        var todayCount = await _context.Bills.CountAsync() + 1;
        var billNumber = !string.IsNullOrWhiteSpace(dto.OfflineBillNumber)
            ? dto.OfflineBillNumber
            : $"AG-{DateTime.UtcNow:yyMMdd}-{todayCount:D4}";
        var createdAt = dto.OfflineCreatedAt ?? DateTime.UtcNow;

        // Customer Tracking & Visit History
        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(dto.CustomerPhone))
        {
            var phone = dto.CustomerPhone.Trim();
            customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
            if (customer == null)
            {
                customer = new Customer
                {
                    Name = dto.CustomerName.Trim(),
                    PhoneNumber = phone,
                    VehicleNumber = dto.VehicleNumber?.Trim(),
                    Address = dto.CustomerAddress?.Trim(),
                    TotalVisits = 1,
                    TotalSpent = totalAmount,
                    LastVisitAt = DateTime.UtcNow
                };
                _context.Customers.Add(customer);
            }
            else
            {
                customer.Name = dto.CustomerName.Trim();
                customer.TotalVisits += 1;
                customer.TotalSpent += totalAmount;
                customer.LastVisitAt = DateTime.UtcNow;
                if (!string.IsNullOrWhiteSpace(dto.VehicleNumber))
                {
                    customer.VehicleNumber = dto.VehicleNumber.Trim();
                }
                if (!string.IsNullOrWhiteSpace(dto.CustomerAddress))
                {
                    customer.Address = dto.CustomerAddress.Trim();
                }
            }
            await _context.SaveChangesAsync();
        }

        // Service Slot & Capacity Validation
        ServiceSlot? selectedSlot = null;
        DateTime? bookingDate = null;

        if (dto.ServiceSlotId.HasValue)
        {
            selectedSlot = await _context.ServiceSlots.FindAsync(dto.ServiceSlotId.Value);
            if (selectedSlot != null)
            {
                bookingDate = dto.ServiceBookingDate?.Date ?? DateTime.UtcNow.Date;

                // Check capacity
                var activeBookings = await _context.ServiceSlotBookings
                    .CountAsync(b => b.ServiceSlotId == selectedSlot.Id && b.BookingDate.Date == bookingDate.Value && b.Status != "Cancelled");

                if (activeBookings >= selectedSlot.Capacity)
                {
                    return BadRequest($"Slot '{selectedSlot.SlotName}' has reached maximum capacity ({selectedSlot.Capacity} bays) for {bookingDate.Value:yyyy-MM-dd}. Please select another slot.");
                }
            }
        }

        var bill = new Bill
        {
            BillNumber = billNumber,
            CustomerId = customer?.Id,
            CustomerName = dto.CustomerName.Trim(),
            CustomerPhone = dto.CustomerPhone.Trim(),
            VehicleNumber = dto.VehicleNumber?.Trim(),
            CustomerAddress = dto.CustomerAddress?.Trim(),
            ServiceSlotId = selectedSlot?.Id,
            ServiceSlotName = selectedSlot?.SlotName ?? dto.ServiceSlotName,
            ServiceBookingDate = bookingDate,
            StaffName = !string.IsNullOrWhiteSpace(dto.StaffName) ? dto.StaffName.Trim() : "Staff",
            StaffId = dto.StaffId,
            SubTotal = subTotal,
            DiscountPercentage = dto.DiscountPercentage,
            DiscountAmount = discountAmount,
            GstPercentage = gstPercentage,
            GstAmount = gstAmount,
            TotalAmount = totalAmount,
            PaymentMode = dto.PaymentMode ?? "Cash",
            PaymentStatus = "Paid",
            Notes = dto.Notes,
            CreatedAt = createdAt,
            Items = billItems
        };

        _context.Bills.Add(bill);
        await _context.SaveChangesAsync();

        // Create Slot Booking record
        if (selectedSlot != null && bookingDate.HasValue)
        {
            var washItem = dto.Items.FirstOrDefault(i => i.CarWashServiceId.HasValue);
            _context.ServiceSlotBookings.Add(new ServiceSlotBooking
            {
                ServiceSlotId = selectedSlot.Id,
                BillId = bill.Id,
                BookingDate = bookingDate.Value,
                CustomerName = dto.CustomerName.Trim(),
                CustomerPhone = dto.CustomerPhone.Trim(),
                VehicleNumber = dto.VehicleNumber?.Trim(),
                ServiceName = washItem?.ItemName ?? "Car Wash / Detailing Service",
                Status = "Booked",
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        return CreatedAtAction(nameof(GetBillById), new { id = bill.Id }, bill);
    }
}
