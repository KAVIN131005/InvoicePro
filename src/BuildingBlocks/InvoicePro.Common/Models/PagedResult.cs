using InvoicePro.Common.Constants;

namespace InvoicePro.Common.Models;

/// <summary>
/// Generic paged result container for list queries across MVC and Web APIs.
/// </summary>
public sealed class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int TotalCount { get; init; }
    public int PageNumber { get; init; } = AppConstants.DefaultPageNumber;
    public int PageSize { get; init; } = AppConstants.DefaultPageSize;
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}
