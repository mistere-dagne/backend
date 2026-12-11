using CarRentalApi.DTOs;
using CarRentalApi.Services.Agency;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalApi.Controllers;

[Route("api/v1/agencies")]
[ApiController]
public class AgencyController : ControllerBase
{
    private readonly IAgencyService _agencyService;

    public AgencyController(IAgencyService agencyService)
    {
        _agencyService = agencyService;
    }

    [HttpGet]
    public ActionResult<List<AgencyResponseDTO>> GetAll()
    {
        var agencies = _agencyService.GetAll();

        return Ok(agencies);
    }

    [HttpGet("{id:int:min(1)}")] // route constraint
    public ActionResult<AgencyResponseDTO> GetById(int id)
    {
        var agency = _agencyService.GetById(id);

        if (agency == null)
        {
            return NotFound();
        }

        return Ok(agency);
    }

    [HttpPost]
    public ActionResult<AgencyResponseDTO> Add(AddAgencyDTO dto)
    {
        var agency = _agencyService.Add(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = agency.Id },
            agency
        );
    }

    [HttpPut("{id:int:min(1)}")]
    public ActionResult<AgencyResponseDTO> Update(
        int id,
        AddAgencyDTO dto)
    {
        var agency = _agencyService.Update(id, dto);

        if (agency == null)
        {
            return NotFound();
        }

        return Ok(agency);
    }

    [HttpDelete("{id:int:min(1)}")]
    public IActionResult Delete(int id)
    {
        var deleted = _agencyService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}