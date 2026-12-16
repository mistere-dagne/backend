namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the restaurant information returned by the API.
/// </summary>
/// <param name="Id">The unique ID of the restaurant.</param>
/// <param name="Name">The restaurant's name.</param>
/// <param name="Address">The restaurant's address.</param>
/// <param name="Phone">The restaurant's contact phone number.</param>
/// <param name="IsActive">Indicates whether the restaurant is active.</param>

public record RestaurantDTO
(
 int Id,
 string Name,
 string Address,
 string Phone,
 bool IsActive
 );

 //these are the specific datas we want sent by z api