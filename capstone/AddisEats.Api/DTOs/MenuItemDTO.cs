namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents a menu item returned by the API.
/// </summary>
/// <param name="Id" example="3">The unique ID of the menu item.</param>
/// <param name="Name" example="Doro Wat">The name of the menu item.</param>
/// <param name="Category" example="Traditional Ethiopian Food">The category the menu item belongs to.</param>
/// <param name="Price" example="450.00">The menu item's original price in Ethiopian Birr.</param>
/// <param name="PriceWithVat" example="517.50">The menu item's price including VAT in Ethiopian Birr.</param>
public record MenuItemDTO(
    int Id,
    string Name,
    string Category,
    decimal Price,
    decimal PriceWithVat
);