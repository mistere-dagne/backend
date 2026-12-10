using CarRentalApi.DTOs;
using CarRentalApi.Models;

namespace CarRentalApi.Mappers;

public static class AgencyMapper
{
    public static Agency ToEntity(AddAgencyDTO dto)
    {
        return new Agency
        {
            Name = dto.Name,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            OwnerName = dto.OwnerName,
            OwnerAddress = dto.OwnerAddress
        };
    }

    public static AgencyResponseDTO ToResponse(Agency agency)
    {
        return new AgencyResponseDTO(
            agency.Id,
            agency.Name,
            agency.Address,
            agency.PhoneNumber,
            agency.Email,
            agency.OwnerName,
            agency.OwnerAddress
        );
    }
}