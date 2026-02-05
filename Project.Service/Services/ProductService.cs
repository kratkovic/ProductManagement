using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Project.Service.Data;
using Project.Service.Entities;

namespace Project.Service.Services;

public sealed class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db) => _db = db;

    public async Task<PagedResult<Product>> GetAsync(ProductQuery query, CancellationToken ct = default)
    {
        query ??= new ProductQuery();
        var (page, pageSize) = QueryableExtensions.NormalizePaging(query.Page, query.PageSize);

        IQueryable<Product> q = _db.Products.AsNoTracking();

        // Filtering
        if (query.CategoryId.HasValue)
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);

        if (query.MinPrice.HasValue)
            q = q.Where(p => p.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            q = q.Where(p => p.Price <= query.MaxPrice.Value);

        if (query.IsActive.HasValue)
            q = q.Where(p => p.IsActive == query.IsActive.Value);

        if (query.InStock.HasValue)
        {
            q = query.InStock.Value
                ? q.Where(p => p.StockQuantity > 0)
                : q.Where(p => p.StockQuantity <= 0);
        }

        // Sorting map (supports "-" prefix)
        var sortMap = new Dictionary<string, Func<IQueryable<Product>, bool, IOrderedQueryable<Product>>>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["price"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.Price).ThenByDescending(x => x.Id)
                : src.OrderBy(x => x.Price).ThenBy(x => x.Id),

            ["name"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.Name).ThenByDescending(x => x.Id)
                : src.OrderBy(x => x.Name).ThenBy(x => x.Id),

            ["createdat"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                : src.OrderBy(x => x.CreatedAt).ThenBy(x => x.Id),

            ["id"] = (src, desc) => desc
                ? src.OrderByDescending(x => x.Id)
                : src.OrderBy(x => x.Id),
        };

        q = q.ApplySorting(
            query.SortBy,
            defaultSort: src => src.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id),
            sortMap: sortMap
        );

        var total = await q.CountAsync(ct);

        var items = await q
            .ApplyPaging(page, pageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));

        // Optional: fail fast if Category doesn't exist (better than FK exception)
        var categoryExists = await _db.ProductCategories.AnyAsync(c => c.Id == product.CategoryId, ct);
        if (!categoryExists)
            throw new InvalidOperationException($"CategoryId {product.CategoryId} does not exist.");

        if (product.CreatedAt == default)
            product.CreatedAt = DateTime.UtcNow;

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        return product;
    }

    public async Task<bool> UpdateAsync(int id, Product product, CancellationToken ct = default)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));

        var existing = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (existing is null) return false;

        // Optional: validate category exists
        var categoryExists = await _db.ProductCategories.AnyAsync(c => c.Id == product.CategoryId, ct);
        if (!categoryExists)
            throw new InvalidOperationException($"CategoryId {product.CategoryId} does not exist.");

        existing.CategoryId = product.CategoryId;
        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.IsActive = product.IsActive;
        // existing.CreatedAt is NOT changed

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (existing is null) return false;

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id, ct);
        if (hasProducts)
            throw new ConflictException("Cannot delete category because it has products.");

        _db.Products.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}