namespace CarRentalApi.DTOs;

public record AddVehicleDTO(
    string Brand,
    string Model,
    int Year,
    string LicensePlate,
    string Color,
    decimal PricePerDay,
    int AgencyId
);