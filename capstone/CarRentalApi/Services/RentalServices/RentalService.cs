using CarRentalApi.Data.SeedData;
using CarRentalApi.DTOs;
using CarRentalApi.Mappers;
using CarRentalApi.Models;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Services.Rental;

public class RentalService : IRentalService
{
    public List<RentalResponseDTO> GetAll(RentalQuery query)
    {   
        var rentals = RentalSeedData.Rentals
            .Where(r => query.CustomerId == null ||
                        r.CustomerId == query.CustomerId)
            .Where(r => query.VehicleId == null ||
                        r.VehicleId == query.VehicleId)
            .Where(r => query.Status == null ||
                        r.Status == query.Status)
            .ToList();

        return rentals
            .Select(RentalMapper.ToResponse)
            .ToList();
    }

    public RentalResponseDTO? GetById(int id)
    {
        var rental = RentalSeedData.Rentals
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
        {
            return null;
        }

        return RentalMapper.ToResponse(rental);
    }
        //
    public RentalResponseDTO Add(AddRentalDTO dto)
    {
        var vehicle = VehicleSeedData.Vehicles
            .First(v => v.Id == dto.VehicleId); //otherwise returns 500 - internal server error

        var rental = RentalMapper.ToEntity(dto);

        rental.Id = RentalSeedData.Rentals.Count > 0
            ? RentalSeedData.Rentals.Max(r => r.Id) + 1
            : 1;    //generating id 

        rental.AgencyId = vehicle.AgencyId; //

        rental.TotalPrice =
            vehicle.PricePerDay * (dto.EndDate.Date - dto.StartDate.Date).Days;

        rental.Status = RentalStatus.Pending;

        RentalSeedData.Rentals.Add(rental);

        return RentalMapper.ToResponse(rental);
    }
        //
    public RentalResponseDTO? Update(int id, AddRentalDTO dto)
    {
        var rental = RentalSeedData.Rentals
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
        {
            return null;
        }

        var vehicle = VehicleSeedData.Vehicles
            .First(v => v.Id == dto.VehicleId);

        RentalMapper.UpdateEntity(rental, dto);

        rental.AgencyId = vehicle.AgencyId;

        rental.TotalPrice =
            vehicle.PricePerDay * (dto.EndDate.Date - dto.StartDate.Date).Days;

        return RentalMapper.ToResponse(rental);
    }

    public bool Delete(int id)
    {
        var rental = RentalSeedData.Rentals
            .FirstOrDefault(r => r.Id == id);

        if (rental == null)
        {
            return false;
        }

        RentalSeedData.Rentals.Remove(rental);

        return true;
    }

}