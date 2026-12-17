namespace AddisEats.Api.DTOs;

/// <summary>
/// Contains the filtering, sorting, and pagination options for restaurant queries.
/// </summary>

public class RestaurantQuery
{   
     /// <summary>
    /// Gets or sets the address used to filter restaurants.
    /// </summary>
    /// <example>Bole</example>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets multiple addresses used to filter restaurants.
    /// </summary>
    /// <example>["Bole", "Kazanchis"]</example>
    public List<string> Addresses { get; set; } = new();

    /// <summary>
    /// Gets or sets the restaurant name used for filtering.
    /// </summary>
    /// <example>Mamas Kitchen</example>
    public string? Name { get; set; }

     /// <summary>
    /// Gets or sets whether to filter by restaurant activity status.
    /// </summary>
    /// <example>true</example>
    public bool? IsActive { get; set; }

    /// <summary>
    /// Gets or sets the requested page number. Defaults to 1.
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the maximum number of results per page. Defaults to 20.
    /// </summary>
    /// <example>20</example>
    public int Limit { get; set; } = 20;

    /// <summary>
    /// Gets or sets the field or expression used to sort restaurant results.
    /// </summary>
    /// <example>Name</example>
    public string? Sort { get; set; }
}