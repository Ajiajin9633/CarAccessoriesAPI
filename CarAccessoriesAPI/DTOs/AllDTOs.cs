namespace CarAccessoriesAPI.DTOs;

public record LoginDto(string PhoneNumber, string Password);

public record AuthResponseDto(
    bool Success,
    string Message,
    string? Token,
    string? FullName,
    string? PhoneNumber,
    string? Role
);

public record CreateStaffDto(
    string Name,
    string PhoneNumber,
    string Role
);

public record StaffUserDto(
    string Id,
    string FullName,
    string PhoneNumber,
    string Role,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateProductDto(
    string Name,
    string Category,
    string ItemType,
    decimal Price,
    decimal CostPrice,
    int StockQuantity,
    int MinStockAlert,
    string? Description,
    string? Brand,
    string? ImageUrl,
    string? ImageUrlsJson = null
);

public record UpdateProductDto(
    int Id,
    string Name,
    string Category,
    string ItemType,
    decimal Price,
    decimal CostPrice,
    int StockQuantity,
    int MinStockAlert,
    string? Description,
    string? Brand,
    string? ImageUrl,
    bool IsActive,
    string? ImageUrlsJson = null
);

public record UpdateStockDto(
    int ProductId,
    int QuantityToAdd,
    string? Remarks
);

public record CreateCarWashServiceDto(
    string Name,
    string VehicleType,
    decimal Price,
    int EstimatedDurationMinutes,
    string? Description
);

public record UpdateCarWashServiceDto(
    int Id,
    string Name,
    string VehicleType,
    decimal Price,
    int EstimatedDurationMinutes,
    string? Description,
    bool IsActive
);

public record CreateBillItemDto(
    int? ProductId,
    int? CarWashServiceId,
    string ItemType,
    string ItemName,
    decimal UnitPrice,
    int Quantity
);

public record CreateBillDto(
    string CustomerName,
    string CustomerPhone,
    string? VehicleNumber,
    string? CustomerAddress,
    string? StaffName,
    string? StaffId,
    decimal DiscountPercentage,
    decimal GstPercentage,
    string PaymentMode,
    string? Notes,
    List<CreateBillItemDto> Items,
    string? OfflineBillNumber = null,
    DateTime? OfflineCreatedAt = null,
    int? ServiceSlotId = null,
    string? ServiceSlotName = null,
    DateTime? ServiceBookingDate = null
);

public record CustomerLookupDto(
    bool Exists,
    int? Id,
    string Name,
    string PhoneNumber,
    string? VehicleNumber,
    string? VehicleModel,
    string? Address,
    int TotalVisits,
    decimal TotalSpent,
    DateTime? LastVisitAt
);

public record StaffSalesSummaryDto(
    string StaffName,
    int InvoicesCount,
    decimal TotalBilled,
    decimal AvgInvoiceValue
);

public record DashboardReportDto(
    decimal TotalRevenue,
    int TotalBillsCount,
    decimal AccessoriesRevenue,
    decimal CarWashRevenue,
    decimal UsedCarsRevenue,
    int TotalStockUnits,
    int LowStockAlertCount,
    decimal TotalDiscountsGiven,
    decimal TotalGstCollected,
    int TotalCustomersCount,
    List<CategorySalesDto> SalesByCategory,
    List<TopSellingItemDto> TopSellingItems,
    List<RecentBillSummaryDto> RecentBills,
    List<StaffSalesSummaryDto> StaffSales,
    List<string>? AvailableStaff = null
);

public record CategorySalesDto(string Category, decimal Amount, int ItemsCount);
public record TopSellingItemDto(string ItemName, int QuantitySold, decimal TotalRevenue);
public record RecentBillSummaryDto(
    int Id,
    string BillNumber,
    string CustomerName,
    string CustomerPhone,
    string? VehicleNumber,
    string? CustomerAddress,
    string StaffName,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal GstAmount,
    decimal TotalAmount,
    string PaymentMode,
    DateTime CreatedAt,
    int ItemsCount,
    string? ServiceSlotName = null,
    DateTime? ServiceBookingDate = null
);

// Service Slot & Capacity DTOs
public record ServiceSlotDto(
    int Id,
    string SlotName,
    string StartTime,
    string EndTime,
    int Capacity,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateServiceSlotDto(
    string SlotName,
    string StartTime,
    string EndTime,
    int Capacity,
    bool IsActive = true
);

public record UpdateServiceSlotDto(
    int Id,
    string SlotName,
    string StartTime,
    string EndTime,
    int Capacity,
    bool IsActive
);

public record SlotAvailabilityDto(
    int Id,
    string SlotName,
    string StartTime,
    string EndTime,
    int Capacity,
    int BookedCount,
    int AvailableCount,
    bool IsAvailable,
    bool IsActive
);

public record ServiceSlotBookingDto(
    int Id,
    int ServiceSlotId,
    string SlotName,
    int? BillId,
    string? BillNumber,
    DateTime BookingDate,
    string CustomerName,
    string CustomerPhone,
    string? VehicleNumber,
    string ServiceName,
    string Status,
    DateTime CreatedAt
);

// Vendor & Purchase Order DTOs
public record CreateVendorDto(
    string Name,
    string? ContactPerson,
    string PhoneNumber,
    string? Email,
    string? Address,
    string? GstNumber
);

public record UpdateVendorDto(
    int Id,
    string Name,
    string? ContactPerson,
    string PhoneNumber,
    string? Email,
    string? Address,
    string? GstNumber,
    bool IsActive
);

public record CreatePurchaseOrderItemDto(
    int? ProductId,
    string ItemName,
    string ItemType,
    int Quantity,
    decimal UnitCostPrice,
    decimal? NewSellingPrice = null
);

public record CreatePurchaseOrderDto(
    int VendorId,
    DateTime OrderDate,
    string? Notes,
    string? StaffName,
    decimal ShippingCharges = 0,
    decimal OtherCharges = 0,
    decimal DiscountAmount = 0,
    List<CreatePurchaseOrderItemDto>? Items = null
);

// File Upload DTOs
public record UploadImageBase64Dto(
    string Base64Data,
    string? FileName,
    string FolderType // "Products" or "UsedCars"
);

public record UploadResponseDto(
    string Url,
    string DiskPath,
    string FileName,
    long SizeBytes
);
