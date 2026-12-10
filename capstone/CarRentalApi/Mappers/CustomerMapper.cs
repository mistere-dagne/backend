using CarRentalApi.DTOs;
using CarRentalApi.Models;

namespace CarRentalApi.Mappers;

public static class CustomerMapper
{
    public static Customer ToEntity(AddCustomerDTO dto)
    {
        return new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            NationalId = dto.NationalId
        };
    }

    public static CustomerResponseDTO ToResponse(Customer customer)
    {
        return new CustomerResponseDTO(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Address,
            customer.PhoneNumber,
            customer.Email,
            customer.NationalId
        );
    }
}