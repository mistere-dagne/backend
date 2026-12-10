using CarRentalApi.Models;

namespace CarRentalApi.Data.SeedData;

public static class AgencySeedData
{
    public static List<Agency> Agencies { get; } = new()
    {
        new Agency
        {
            Id = 1,
            Name = "Addis Car Rentals",
            Address = "Bole, Addis Ababa",
            PhoneNumber = "0911000001",
            Email = "info@addiscarrentals.com",
            OwnerName = "Abebe Kebede",
            OwnerAddress = "Addis Ababa"
        }
    };
}