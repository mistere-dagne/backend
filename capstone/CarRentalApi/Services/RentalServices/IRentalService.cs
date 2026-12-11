using CarRentalApi.DTOs;

namespace CarRentalApi.Services.Rental;

public interface IRentalService
{
    List<RentalResponseDTO> GetAll();

    RentalResponseDTO? GetById(int id);

    RentalResponseDTO Add(AddRentalDTO dto);

    RentalResponseDTO? Update(int id, AddRentalDTO dto);

    bool Delete(int id);
}
