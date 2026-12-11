namespace CarRentalApi.DTOs;

public record AddRentalDTO(
    int VehicleId,
    int CustomerId,
    DateTime StartDate,
    DateTime EndDate
);
