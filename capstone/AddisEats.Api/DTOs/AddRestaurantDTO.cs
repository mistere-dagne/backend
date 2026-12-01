namespace AddisEats.Api.DTOs;

public record AddRestaurantDTO(
    string Name,
    string Address,
    string Phone,
    string OwnerName,
    string OwnerPhone
);