using CarRentalApi.Models;

namespace CarRentalApi.Data.SeedData;

public static class RentalSeedData
{
    public static List<Rental> Rentals { get; } = new()
    {
        new Rental
        {
            Id = 1,
            VehicleId = 1,
            CustomerId = 1,
            AgencyId = 1,
            StartDate = DateTime.Today.AddDays(1),
            EndDate = DateTime.Today.AddDays(4),
            TotalPrice = 225,
            Status = RentalStatus.Pending
        }
    };
}