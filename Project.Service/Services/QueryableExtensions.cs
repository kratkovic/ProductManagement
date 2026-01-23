using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.Service.Services;

public static class QueryableExtensions
{
    /// <summary>
    /// Applies sorting based on sortBy string. Supports "-" prefix for descending.
    /// Example: "name", "-price", "createdAt".
    /// If sortBy is null/empty or unknown -> defaultSort.
    /// </summary>
    public static IQueryable<T> ApplySorting<T>(
        this IQueryable<T> query,
        string? sortBy,
        Func<IQueryable<T>, IOrderedQueryable<T>> defaultSort,
        IReadOnlyDictionary<string, Func<IQueryable<T>, bool, IOrderedQueryable<T>>> sortMap)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return defaultSort(query);

        var trimmed = sortBy.Trim();
        var desc = trimmed.StartsWith("-", StringComparison.Ordinal);
        var key = desc ? trimmed[1..] : trimmed;
        key = key.Trim().ToLowerInvariant();

        return sortMap.TryGetValue(key, out var sorter)
            ? sorter(query, desc)
            : defaultSort(query);
    }

    /// <summary>
    /// Normalizes page/pageSize and applies Skip/Take.
    /// </summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, int page, int pageSize, int maxPageSize = 200)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > maxPageSize) pageSize = maxPageSize;

        var skip = (page - 1) * pageSize;
        return query.Skip(skip).Take(pageSize);
    }

    public static (int Page, int PageSize) NormalizePaging(int page, int pageSize, int maxPageSize = 200)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > maxPageSize) pageSize = maxPageSize;
        return (page, pageSize);
    }
}