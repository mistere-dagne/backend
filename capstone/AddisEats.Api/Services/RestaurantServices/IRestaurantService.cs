using AddisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services.RestaurantServices;

public interface IRestaurantService
{
    //get by id method
    Restaurant? GetById(int id); //nullable
   //another method
    List<Restaurant> GetAll(RestaurantQuery query); //object carries all z filtering and pagination values - to improve code readability
    // List<Restaurant> Search(string? area); //query for search //but nvm lets include it in the above function
}