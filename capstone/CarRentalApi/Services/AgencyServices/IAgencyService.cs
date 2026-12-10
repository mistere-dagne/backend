using CarRentalApi.DTOs;

namespace CarRentalApi.Services.Agency;

public interface IAgencyService
{
    List<AgencyResponseDTO> GetAll();

    AgencyResponseDTO? GetById(int id);

    AgencyResponseDTO Add(AddAgencyDTO dto);

    AgencyResponseDTO? Update(int id, AddAgencyDTO dto);

    bool Delete(int id);
}