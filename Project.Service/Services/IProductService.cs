using Project.Service.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Services
{
    public sealed class ProductQuery
    {
        public int? CategoryId { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }

        public bool? IsActive { get; init; }            // true/false/null
        public bool? InStock { get; init; }             // true => StockQuantity > 0

        public string? SortBy { get; init; }            // "price" | "name" | "createdAt" (+ optional "-")
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    // PRODUCT SERVICE
    public interface IProductService
    {
        Task<PagedResult<Product>> GetAsync(ProductQuery query, CancellationToken ct = default);
        Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<Product> CreateAsync(Product product, CancellationToken ct = default);

        /// <summary>Returns false if not found.</summary>
        Task<bool> UpdateAsync(int id, Product product, CancellationToken ct = default);

        /// <summary>Returns false if not found.</summary>
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
