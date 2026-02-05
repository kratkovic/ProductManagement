using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Project.Service.Data;
using Project.Service.Entities;

namespace Project.Service.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ProductCategory>> GetAsync(CategoryQuery query, CancellationToken ct = default)
    {
        query ??= new CategoryQuery();
        var (page, pageSize) = QueryableExtensions.NormalizePaging(query.Page, query.PageSize);

        IQueryable<ProductCategory> q = _db.ProductCategories.AsNoTracking();

        // Filtering (search by name/description)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(c =>
                EF.Functions.Like(c.Name, $"%{s}%") ||
                (c.Description != null && EF.Functions.Like(c.Description, $"%{s}%")));
        }

        // Sorting map
        var sortMap = new Dictionary<string, Func<IQueryable<ProductCategory>, bool, IOrderedQueryable<ProductCategory>>>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id)
                : src.OrderBy(x => x.Name).ThenBy(x => x.Id),

            ["id"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.Id)
                : src.OrderBy(x => x.Id),
        };

        q = q.ApplySorting(
            query.SortBy,
            defaultSort: src => src.OrderBy(x => x.Name).ThenBy(x => x.Id),
            sortMap: sortMap
        );

        var total = await q.CountAsync(ct);

        var items = await q
            .ApplyPaging(page, pageSize)
            .ToListAsync(ct);

        return new PagedResult<ProductCategory>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductCategory?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.ProductCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ProductCategory> CreateAsync(ProductCategory category, CancellationToken ct = default)
    {
        if (category is null) throw new ArgumentNullException(nameof(category));

        category.Name = category.Name.Trim();

        var exists = await _db.ProductCategories.AnyAsync(c => c.Name == category.Name, ct);
        if (exists)
            throw new ConflictException($"Category with name '{category.Name}' already exists.");

        _db.ProductCategories.Add(category);

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (DbUpdateExceptionHelpers.IsUniqueViolation(ex))
        {
            throw new ConflictException($"Category with name '{category.Name}' already exists.", ex);
        }

        return category;
    }

    public async Task<bool> UpdateAsync(int id, ProductCategory category, CancellationToken ct = default)
    {
        if (category is null) throw new ArgumentNullException(nameof(category));

        var existing = await _db.ProductCategories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (existing is null) return false;

        existing.Name = category.Name;
        existing.Description = category.Description;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _db.ProductCategories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (existing is null) return false;

        _db.ProductCategories.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}