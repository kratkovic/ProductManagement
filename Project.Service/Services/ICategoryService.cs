using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Project.Service.Entities;

namespace Project.Service.Services;

// Query modeli za listanje (filter/sort/page)
public sealed class CategoryQuery
{
    public string? Search { get; init; }            // npr. po Name/Description
    public string? SortBy { get; init; }            // "name" ili "-name"
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

// CATEGORY SERVICE
public interface ICategoryService
{
    Task<PagedResult<ProductCategory>> GetAsync(CategoryQuery query, CancellationToken ct = default);
    Task<ProductCategory?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<ProductCategory> CreateAsync(ProductCategory category, CancellationToken ct = default);

    /// <summary>Returns false if not found.</summary>
    Task<bool> UpdateAsync(int id, ProductCategory category, CancellationToken ct = default);

    /// <summary>Returns false if not found.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

