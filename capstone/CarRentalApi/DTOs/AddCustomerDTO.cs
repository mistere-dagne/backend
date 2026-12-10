namespace CarRentalApi.DTOs;

public record AddCustomerDTO
(
    string FirstName,
    string LastName,
    string Address,
    string PhoneNumber,
    string Email,
    string NationalId
);