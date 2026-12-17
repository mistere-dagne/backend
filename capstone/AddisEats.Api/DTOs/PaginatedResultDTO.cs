namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents a paginated collection of results.
/// </summary>
/// <typeparam name="T">The type of items contained in the result.</typeparam>

public class PaginatedResultDTO<T>
{
    /// <summary>
    /// Gets or sets the items returned for the current page.
    /// </summary>
    /// <example>[{"id":14,"name":"Addis Kitchen","address":"Bole, Addis Ababa","phone":"0912000000","isActive":true}]</example>
    public List<T> Data { get; set; } = new List<T>(); //T = generic type parameter
    
    /// <summary>
    /// Gets or sets the total number of matching items across all pages.
    /// </summary>
    /// <example>45</example>
    public int TotalCount { get; set; }

    /// <summary>
    /// Gets or sets the current page number.
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of items per page.
    /// </summary>
    /// <example>20</example>
    public int PageSize { get; set; }
}