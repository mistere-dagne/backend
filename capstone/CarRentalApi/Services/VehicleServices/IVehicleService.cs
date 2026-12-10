using CarRentalApi.DTOs;

namespace CarRentalApi.Services.Vehicle;

public interface IVehicleService
{
    List<VehicleResponseDTO> GetAll();

    VehicleResponseDTO? GetById(int id);

    VehicleResponseDTO Add(AddVehicleDTO dto);

    VehicleResponseDTO? Update(int id, AddVehicleDTO dto);

    bool Delete(int id);
}
