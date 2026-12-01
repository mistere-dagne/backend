using AddisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services.RestaurantServices;

public interface IRestaurantService
{
    //get by id method
    Restaurant? GetById(int id); //nullable
   //another method
    // List<Restaurant> GetAll(RestaurantQuery query); //object carries all z filtering and pagination values 
    PaginatedResultDTO<RestaurantDTO> GetAll(RestaurantQuery query);
    
    //another end point //d57
    Restaurant AddRestaurant(AddRestaurantDTO addDTO);
}   