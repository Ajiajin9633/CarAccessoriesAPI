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
    string? ImageUrl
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
    bool IsActive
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
    DateTime? OfflineCreatedAt = null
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
    List<StaffSalesSummaryDto> StaffSales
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
    int ItemsCount
);
