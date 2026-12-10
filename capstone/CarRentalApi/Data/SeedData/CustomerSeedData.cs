using CarRentalApi.Models;

namespace CarRentalApi.Data.SeedData;

public static class CustomerSeedData
{
    public static List<Customer> Customers {get;}= new()
    {
        new Customer
        {
            Id = 1,
            FirstName = "Mekdes",
            LastName = "Tesfaye",
            Address = "Bole, Addis Ababa",
            PhoneNumber = "0911000002",
            Email = "mekdes@example.com",
            NationalId = "ET-10001"
        },
        new Customer
        {
            Id = 2,
            FirstName = "Dawit",
            LastName = "Bekele",
            Address = "Kazanchis, Addis Ababa",
            PhoneNumber = "0911000003",
            Email = "dawit@example.com",
            NationalId = "ET-10002"
        }
    };
}