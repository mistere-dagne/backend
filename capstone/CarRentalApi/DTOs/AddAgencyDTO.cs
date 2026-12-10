namespace CarRentalApi.DTOs;

public record AddAgencyDTO
(
    string Name,
    string Address,
    string PhoneNumber,
    string Email,
    string OwnerName,
    string OwnerAddress
);