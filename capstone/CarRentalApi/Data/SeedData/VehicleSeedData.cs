using CarRentalApi.Models;

namespace CarRentalApi.Data.SeedData;

public static class VehicleSeedData
{
    public static List<Vehicle> Vehicles { get; } = new()
    {
        new Vehicle
        {
            Id = 1,
            Brand = "Toyota",
            Model = "Corolla",
            Year = 2022,
            LicensePlate = "AA-12345",
            Color = "White",
            PricePerDay = 75,
            IsAvailable = true,
            AgencyId = 1
        },
        new Vehicle
        {
            Id = 2,
            Brand = "Hyundai",
            Model = "Accent",
            Year = 2021,
            LicensePlate = "AA-67890",
            Color = "Silver",
            PricePerDay = 60,
            IsAvailable = true,
            AgencyId = 1
        }
    };
}