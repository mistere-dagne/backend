using CarRentalApi.DTOs;

namespace CarRentalApi.Services.Customer;

public interface ICustomerService
{
    List<CustomerResponseDTO> GetAll();

    CustomerResponseDTO? GetById(int id);

    CustomerResponseDTO Add(AddCustomerDTO dto);

    CustomerResponseDTO? Update(int id, AddCustomerDTO dto);

    bool Delete(int id);
}
