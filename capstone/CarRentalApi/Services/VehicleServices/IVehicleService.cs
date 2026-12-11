using CarRentalApi.DTOs;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Services.Vehicle;

public interface IVehicleService
{
    List<VehicleResponseDTO> GetAll(VehicleQuery query);

    VehicleResponseDTO? GetById(int id);

    VehicleResponseDTO Add(AddVehicleDTO dto);

    VehicleResponseDTO? Update(int id, AddVehicleDTO dto);

    bool Delete(int id);
}
