namespace Products.Application.Products;

public sealed class ProductQueryParameters
{
    public string? Colour { get; init; }

    public string? Category { get; init; }

    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? SortBy { get; init; } = "createdAtUtc";

    public string? SortDirection { get; init; } = "desc";
}
