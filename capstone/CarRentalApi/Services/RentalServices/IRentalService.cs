using CarRentalApi.DTOs;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Services.Rental;

public interface IRentalService
{
    List<RentalResponseDTO> GetAll(RentalQuery query);

    RentalResponseDTO? GetById(int id);

    RentalResponseDTO Add(AddRentalDTO dto);

    RentalResponseDTO? Update(int id, AddRentalDTO dto);

    bool Delete(int id);
}
