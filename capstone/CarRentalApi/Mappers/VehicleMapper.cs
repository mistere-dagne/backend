using CarRentalApi.DTOs;
using CarRentalApi.Models;

namespace CarRentalApi.Mappers;

public static class VehicleMapper
{
    public static Vehicle ToEntity(AddVehicleDTO dto)
    {
        return new Vehicle
        {
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            LicensePlate = dto.LicensePlate,
            Color = dto.Color,
            PricePerDay = dto.PricePerDay,
            AgencyId = dto.AgencyId
        };
    }

    public static VehicleResponseDTO ToResponse(Vehicle vehicle)
    {
        return new VehicleResponseDTO(
            vehicle.Id,
            vehicle.Brand,
            vehicle.Model,
            vehicle.Year,
            vehicle.LicensePlate,
            vehicle.Color,
            vehicle.PricePerDay,
            vehicle.IsAvailable,
            vehicle.AgencyId
        );
    }

    public static void UpdateEntity(Vehicle vehicle, AddVehicleDTO dto)
    {
        vehicle.Brand = dto.Brand;
        vehicle.Model = dto.Model;
        vehicle.Year = dto.Year;
        vehicle.LicensePlate = dto.LicensePlate;
        vehicle.Color = dto.Color;
        vehicle.PricePerDay = dto.PricePerDay;
        vehicle.AgencyId = dto.AgencyId;
    }
}