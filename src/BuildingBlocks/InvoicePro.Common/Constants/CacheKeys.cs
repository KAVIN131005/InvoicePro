namespace InvoicePro.Common.Constants;

/// <summary>
/// Centralized cache key templates for Redis and in-memory caching.
/// </summary>
public static class CacheKeys
{
    public const string ProductCatalogueAll = "invoicepro:products:active";
    public static string ProductById(Guid id) => $"invoicepro:products:{id}";
    public static string CustomerById(Guid id) => $"invoicepro:customers:{id}";
}
