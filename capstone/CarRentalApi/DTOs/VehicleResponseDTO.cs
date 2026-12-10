namespace CarRentalApi.DTOs;

public record VehicleResponseDTO(
    int Id,
    string Brand,
    string Model,
    int Year,
    string LicensePlate,
    string Color,
    decimal PricePerDay,
    bool IsAvailable,
    int AgencyId
);