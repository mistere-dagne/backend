using CarRentalApi.DTOs;
using CarRentalApi.Services.Rental;
using Microsoft.AspNetCore.Mvc;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Controllers;

[Route("api/v1/rentals")]
[ApiController]
public class RentalController : ControllerBase
{
    private readonly IRentalService _rentalService;

    public RentalController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    [HttpGet]
    public ActionResult<List<RentalResponseDTO>> GetAll([FromQuery] RentalQuery query)
    {
        var rentals = _rentalService.GetAll(query);

        return Ok(rentals);
    }

    [HttpGet("{id:int:min(1)}")]
    public ActionResult<RentalResponseDTO> GetById(int id)
    {
        var rental = _rentalService.GetById(id);

        if (rental == null)
        {
            return NotFound();
        }

        return Ok(rental);
    }

    [HttpPost]
    public ActionResult<RentalResponseDTO> Add(AddRentalDTO dto)
    {
            var rental = _rentalService.Add(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = rental.Id },
                rental
            );
    }

    [HttpPut("{id:int:min(1)}")]
    public ActionResult<RentalResponseDTO> Update(int id, AddRentalDTO dto)
    {
            var rental = _rentalService.Update(id, dto);

            if (rental == null)
            {
                return NotFound();
            }

            return Ok(rental);
    }

    [HttpDelete("{id:int:min(1)}")]
    public IActionResult Delete(int id)
    {
        var deleted = _rentalService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
