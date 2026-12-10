using CarRentalApi.Data.SeedData;
using CarRentalApi.DTOs;
using CarRentalApi.Mappers;

namespace CarRentalApi.Services.Agency;

public class AgencyService : IAgencyService
{
    public List<AgencyResponseDTO> GetAll()
    {
        return AgencySeedData.Agencies
            .Select(AgencyMapper.ToResponse)
            .ToList();
    }

    public AgencyResponseDTO? GetById(int id)
    {
        var agency = AgencySeedData.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
        {
            return null;
        }

        return AgencyMapper.ToResponse(agency);
    }

    public AgencyResponseDTO Add(AddAgencyDTO dto)
    {
        var agency = AgencyMapper.ToEntity(dto);

        agency.Id = AgencySeedData.Agencies.Count > 0
            ? AgencySeedData.Agencies.Max(a => a.Id) + 1
            : 1;

        AgencySeedData.Agencies.Add(agency);

        return AgencyMapper.ToResponse(agency);
    }

    public AgencyResponseDTO? Update(int id, AddAgencyDTO dto)
    {
        var agency = AgencySeedData.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
        {
            return null;
        }

        AgencyMapper.UpdateEntity(agency, dto);

        return AgencyMapper.ToResponse(agency);
    }

    public bool Delete(int id)
    {
        var agency = AgencySeedData.Agencies
            .FirstOrDefault(a => a.Id == id);

        if (agency == null)
        {
            return false;
        }

        AgencySeedData.Agencies.Remove(agency);

        return true;
    }
}