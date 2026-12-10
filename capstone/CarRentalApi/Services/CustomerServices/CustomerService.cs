
using CarRentalApi.Data.SeedData;
using CarRentalApi.DTOs;
using CarRentalApi.Mappers;

namespace CarRentalApi.Services.Customer;

public class CustomerService : ICustomerService
{
    public List<CustomerResponseDTO> GetAll()
    {
        return CustomerSeedData.Customers
            .Select(CustomerMapper.ToResponse)
            .ToList();
    }

    public CustomerResponseDTO? GetById(int id)
    {
        var customer = CustomerSeedData.Customers
            .FirstOrDefault(c => c.Id == id);

        if (customer == null)
        {
            return null;
        }

        return CustomerMapper.ToResponse(customer);
    }

    public CustomerResponseDTO Add(AddCustomerDTO dto)
    {
        var customer = CustomerMapper.ToEntity(dto);

        customer.Id = CustomerSeedData.Customers.Count > 0
            ? CustomerSeedData.Customers.Max(c => c.Id) + 1
            : 1;

        CustomerSeedData.Customers.Add(customer);

        return CustomerMapper.ToResponse(customer);
    }

    public CustomerResponseDTO? Update(int id, AddCustomerDTO dto)
    {
        var customer = CustomerSeedData.Customers
            .FirstOrDefault(c => c.Id == id);

        if (customer == null)
        {
            return null;
        }

        CustomerMapper.UpdateEntity(customer, dto);

        return CustomerMapper.ToResponse(customer);
    }

    public bool Delete(int id)
    {
        var customer = CustomerSeedData.Customers
            .FirstOrDefault(c => c.Id == id);

        if (customer == null)
        {
            return false;
        }

        CustomerSeedData.Customers.Remove(customer);

        return true;
    }
}
