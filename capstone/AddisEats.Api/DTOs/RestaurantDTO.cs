namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the restaurant information returned by the API.
/// </summary>
/// <param name="Id" example="14">The unique ID of the restaurant.</param>
/// <param name="Name" example="Addis Kitchen">The restaurant's name.</param>
/// <param name="Address" example="Bole, Addis Ababa">The restaurant's address.</param>
/// <param name="Phone" example="0912000000">The restaurant's contact phone number.</param>
/// <param name="IsActive" example="true">Indicates whether the restaurant is active.</param>
public record RestaurantDTO
(
 int Id,
 string Name,
 string Address,
 string Phone,
 bool IsActive
 );

 //these are the specific datas we want sent by z api