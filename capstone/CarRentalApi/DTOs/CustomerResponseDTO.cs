namespace CarRentalApi.DTOs;

public record CustomerResponseDTO(
    int Id,
    string FirstName,
    string LastName,
    string Address,
    string PhoneNumber,
    string Email,
    string NationalId
);