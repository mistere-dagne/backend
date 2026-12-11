using CarRentalApi.Services.Vehicle;
using Microsoft.AspNetCore.Mvc;
using CarRentalApi.DTOs;
using CarRentalApi.DTOs.Queries;

namespace CarRentalApi.Controllers;

[Route("api/v1/vehicles")]
[ApiController]
public class VehicleController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehicleController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }
    // dependency injection

    //1st end point
    [HttpGet]
    public ActionResult<List<VehicleResponseDTO>> GetAll([FromQuery] VehicleQuery query)
    {
        var vehicles = _vehicleService.GetAll(query);

        return Ok(vehicles);
    }

    //2nd end point 
    [HttpGet("{id:int:min(1)}")]
    public ActionResult<VehicleResponseDTO> GetById(int id)
    {
        var vehicle = _vehicleService.GetById(id);

        if (vehicle == null)
        {
            return NotFound();
        }

        return Ok(vehicle);
    }

    //3rd
    [HttpPost]
    public ActionResult<VehicleResponseDTO> Add(AddVehicleDTO dto)
    {
        var vehicle = _vehicleService.Add(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = vehicle.Id },
            vehicle
        );
    }

    //4th

    [HttpPut("{id:int:min(1)}")]
    public ActionResult<VehicleResponseDTO> Update(int id, AddVehicleDTO dto)
    {
        var vehicle = _vehicleService.Update(id, dto);

        if (vehicle == null)
        {
            return NotFound();
        }

        return Ok(vehicle);
    }

    //5th

    [HttpDelete("{id:int:min(1)}")]
    public IActionResult Delete(int id)
    {
        var deleted = _vehicleService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

}
