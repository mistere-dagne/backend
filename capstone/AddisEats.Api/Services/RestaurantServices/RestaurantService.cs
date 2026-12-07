using AddisEats.Api.Data ;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mappers;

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
    public PaginatedResultDTO<RestaurantDTO> GetAll(RestaurantQuery query)
    {
        var page = Math.Max(query.Page, 1);
        var limit = Math.Clamp(query.Limit, 1, 50);

        var restaurants = allRestaurants
            .Where(r=>query.Address==null || r.Address == query.Address)
            .Where(r => query.Addresses.Count == 0 || query.Addresses.Contains(r.Address))
            .Where(r => query.Name == null || r.Name == query.Name)     // r.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase))
            .Where(r => query.IsActive == null || r.IsActive == query.IsActive)
            .OrderBy(r=>r.Name)
            .ToList();

        var totalCount = restaurants.Count;

        var sortedRestaurants = query.Sort?.ToLowerInvariant() switch
        {
            "name" => restaurants.OrderBy(r => r.Name),
            "-name" => restaurants.OrderByDescending(r => r.Name),
            "address" => restaurants.OrderBy(r => r.Address),
            "-address" => restaurants.OrderByDescending(r => r.Address),
            _ => restaurants.OrderBy(r => r.Name) //default
        };


        var toReturn = sortedRestaurants
        .Skip((page - 1) * limit)
        .Take(limit)
        .ToList();

        PaginatedResultDTO<RestaurantDTO> resultDTO =
        new PaginatedResultDTO<RestaurantDTO>
        {
            TotalCount = totalCount,
            Page = page,
            PageSize = limit,
            Data = toReturn.Select(r => r.ToDTO()).ToList()
        };

        return resultDTO;   
    }

    //d57class
    public Restaurant AddRestaurant(AddRestaurantDTO addDTO)
    {
        var id = allRestaurants.Max(r => r.Id) + 1; //

        var restaurant = addDTO.ToRestaurant(id); //bc id is init at creation

        allRestaurants.Add(restaurant);

        return restaurant;
    }
}