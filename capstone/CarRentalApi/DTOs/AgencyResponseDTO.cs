namespace CarRentalApi.DTOs;

public record AgencyResponseDTO(
    int Id,
    string Name,
    string Address,
    string PhoneNumber,
    string Email,
    string OwnerName,
    string OwnerAddress
);