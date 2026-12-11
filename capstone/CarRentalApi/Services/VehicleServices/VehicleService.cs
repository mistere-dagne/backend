using CarRentalApi.Data.SeedData;
using CarRentalApi.DTOs;
using CarRentalApi.Mappers;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Services.Vehicle;

public class VehicleService : IVehicleService
{
    public List<VehicleResponseDTO> GetAll(VehicleQuery query)
    {   
        var vehicles = VehicleSeedData.Vehicles
            .Where(v => query.AgencyId == null || v.AgencyId == query.AgencyId)
            .Where(v => string.IsNullOrWhiteSpace(query.Brand) ||
                        v.Brand.Contains(query.Brand, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return vehicles
            .Select(VehicleMapper.ToResponse)
            .ToList();
    }

    public VehicleResponseDTO? GetById(int id)
    {
        var vehicle = VehicleSeedData.Vehicles
            .FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
        {
            return null;
        }

        return VehicleMapper.ToResponse(vehicle);
    }

    public VehicleResponseDTO Add(AddVehicleDTO dto)
    {
        var vehicle = VehicleMapper.ToEntity(dto);

        vehicle.Id = VehicleSeedData.Vehicles.Count > 0
            ? VehicleSeedData.Vehicles.Max(v => v.Id) + 1
            : 1;

        VehicleSeedData.Vehicles.Add(vehicle);

        return VehicleMapper.ToResponse(vehicle);
    }

    public VehicleResponseDTO? Update(int id, AddVehicleDTO dto)
    {
        var vehicle = VehicleSeedData.Vehicles
            .FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
        {
            return null;
        }

        VehicleMapper.UpdateEntity(vehicle, dto);

        return VehicleMapper.ToResponse(vehicle);
    }

    public bool Delete(int id)
    {
        var vehicle = VehicleSeedData.Vehicles
            .FirstOrDefault(v => v.Id == id);

        if (vehicle == null)
        {
            return false;
        }

        VehicleSeedData.Vehicles.Remove(vehicle);

        return true;
    }
}
