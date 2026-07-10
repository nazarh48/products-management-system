using Products.Application.Products;

namespace Products.Application.Dashboard;

public sealed record ChartSliceDto(string Label, int Count);

public sealed record DashboardSummaryDto(
    int TotalProducts,
    int ActiveProducts,
    int LowStockProducts,
    int OutOfStockProducts,
    decimal TotalInventoryValue,
    int DistinctColours,
    IReadOnlyList<ChartSliceDto> ProductsByColour,
    IReadOnlyList<ChartSliceDto> ProductsByCategory,
    IReadOnlyList<ProductDto> RecentlyAddedProducts,
    IReadOnlyList<ProductDto> LowStockProductList);
