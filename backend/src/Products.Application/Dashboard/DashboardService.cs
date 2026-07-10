using Products.Application.Interfaces;
using Products.Application.Products;
using Products.Domain.Constants;

namespace Products.Application.Dashboard;

public sealed class DashboardService(IProductRepository productRepository) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);

        var activeProducts = products.Count(product => product.IsActive);
        var lowStock = products
            .Where(product => product.StockQuantity > 0 && product.StockQuantity <= ProductRules.LowStockThreshold)
            .OrderBy(product => product.StockQuantity)
            .ThenBy(product => product.Name)
            .ToList();

        return new DashboardSummaryDto(
            products.Count,
            activeProducts,
            lowStock.Count,
            products.Count(product => product.StockQuantity == 0),
            products.Sum(product => product.Price * product.StockQuantity),
            products.Select(product => product.Colour).Distinct(StringComparer.OrdinalIgnoreCase).Count(),
            products.GroupBy(product => product.Colour, StringComparer.OrdinalIgnoreCase)
                .Select(group => new ChartSliceDto(group.First().Colour, group.Count()))
                .OrderByDescending(slice => slice.Count)
                .ToList(),
            products.GroupBy(product => product.Category, StringComparer.OrdinalIgnoreCase)
                .Select(group => new ChartSliceDto(group.First().Category, group.Count()))
                .OrderByDescending(slice => slice.Count)
                .ToList(),
            products.OrderByDescending(product => product.CreatedAtUtc).Take(6).Select(product => product.ToDto()).ToList(),
            lowStock.Take(6).Select(product => product.ToDto()).ToList());
    }
}
