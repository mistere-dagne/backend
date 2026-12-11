using CarRentalApi.DTOs;
using CarRentalApi.Models;

namespace CarRentalApi.Mappers;

public static class RentalMapper
{
    public static Rental ToEntity(AddRentalDTO dto)
    {
        return new Rental
        {
            VehicleId = dto.VehicleId,
            CustomerId = dto.CustomerId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };
    }

    public static RentalResponseDTO ToResponse(Rental rental)
    {
        return new RentalResponseDTO(
            rental.Id,
            rental.VehicleId,
            rental.CustomerId,
            rental.AgencyId,
            rental.StartDate,
            rental.EndDate,
            rental.TotalPrice,
            rental.Status
        );
    }

    public static void UpdateEntity(Rental rental, AddRentalDTO dto)
    {
        rental.VehicleId = dto.VehicleId;
        rental.CustomerId = dto.CustomerId;
        rental.StartDate = dto.StartDate;
        rental.EndDate = dto.EndDate;
    }
}
