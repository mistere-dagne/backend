using CarRentalApi.Models;

namespace CarRentalApi.DTOs.Queries;

public class RentalQuery
{
    public int? CustomerId { get; set; }

    public int? VehicleId { get; set; }

    public RentalStatus? Status { get; set; }
}