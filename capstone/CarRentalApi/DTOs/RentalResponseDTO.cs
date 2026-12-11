using CarRentalApi.Models;

namespace CarRentalApi.DTOs;

public record RentalResponseDTO(
    int Id,
    int VehicleId,
    int CustomerId,
    int AgencyId,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalPrice,
    RentalStatus Status
);
