using AddisEats.Api.Data ;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services.RestaurantServices;

public class RestaurantService : IRestaurantService   //implementation of interface
{
    //we first need to bring datas before implementation
    //we need a variable 
    private readonly List<Restaurant> allRestaurants = SeedData.restaurants;
    //
    public Restaurant? GetById(int id)
    {
        return allRestaurants.Where(r=>r.Id==id).FirstOrDefault();
    }
    //
    public List<Restaurant> GetAll(RestaurantQuery query)
    {
        var restaurants = allRestaurants
            .Where(r=>query.Address==null || r.Address == query.Address)
            .Where(r => query.Addresses.Count == 0 || query.Addresses.Contains(r.Address))
            .Where(r => query.Name == null || r.Name == query.Name)     // r.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase))
            .Where(r => query.IsActive == null || r.IsActive == query.IsActive)
            .OrderBy(r=>r.Name)
            .ToList();
        return restaurants; //returns objects
    }
}