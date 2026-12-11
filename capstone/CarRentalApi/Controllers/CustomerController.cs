using CarRentalApi.DTOs;
using CarRentalApi.Services.Customer;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalApi.Controllers;

[Route("api/v1/customers")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public ActionResult<List<CustomerResponseDTO>> GetAll()
    {
        var customers = _customerService.GetAll();

        return Ok(customers);
    }

    [HttpGet("{id:int:min(1)}")]
    public ActionResult<CustomerResponseDTO> GetById(int id)
    {
        var customer = _customerService.GetById(id);

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpPost]
    public ActionResult<CustomerResponseDTO> Add(AddCustomerDTO dto)
    {
        var customer = _customerService.Add(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            customer
        );
    }

    [HttpPut("{id:int:min(1)}")]
    public ActionResult<CustomerResponseDTO> Update(int id, AddCustomerDTO dto)
    {
        var customer = _customerService.Update(id, dto);

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpDelete("{id:int:min(1)}")]
    public IActionResult Delete(int id)
    {
        var deleted = _customerService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
