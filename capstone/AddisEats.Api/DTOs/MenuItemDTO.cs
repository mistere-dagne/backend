namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents a menu item returned by the API.
/// </summary>
/// <param name="Id">The unique ID of the menu item.</param>
/// <param name="Name">The name of the menu item.</param>
/// <param name="Category">The category the menu item belongs to.</param>
/// <param name="Price">The menu item's original price.</param>
/// <param name="PriceWithVat">The menu item's price including VAT.</param>

public record MenuItemDTO(
    int Id,
    string Name,
    string Category,
    decimal Price,
    decimal PriceWithVat
);