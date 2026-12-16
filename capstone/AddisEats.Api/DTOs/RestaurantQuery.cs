namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the filtering, sorting, and pagination options for restaurant queries.
/// </summary>

public class RestaurantQuery
{   
     /// <summary>
    /// Gets or sets the address used to filter restaurants.
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets multiple addresses used to filter restaurants.
    /// </summary>
    public List<string> Addresses { get; set; } = new();

    /// <summary>
    /// Gets or sets the restaurant name used for filtering.
    /// </summary>
    public string? Name { get; set; }

     /// <summary>
    /// Gets or sets whether to filter by restaurant activity status.
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Gets or sets the requested page number. Defaults to 1.
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the maximum number of results per page. Defaults to 20.
    /// </summary>
    public int Limit { get; set; } = 20;

    /// <summary>
    /// Gets or sets the field or expression used to sort restaurant results.
    /// </summary>
    public string? Sort { get; set; }
}