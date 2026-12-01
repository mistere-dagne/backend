using AddisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Mappers;

public static class RestaurantMapper //maps class(model) to DTO
{
    public static RestaurantDTO ToDTO(this Restaurant restaurant)  // a function named ToDTO //this: oop concept //returns a record object(ie RestaurantDTO) 
    {
        return new RestaurantDTO(  //this is hardcode but search for a package? AutoMapper - it does automatically in one line map
            restaurant.Id,
            restaurant.Name,
            restaurant.Address,
            restaurant.Phone,
            restaurant.IsActive
        );
    }

    //d57
    public static Restaurant ToRestaurant(this AddRestaurantDTO addDTO, int id)
    {
        return new Restaurant
        {
            Id = id,
            Name = addDTO.Name,
            Address = addDTO.Address,
            Phone = addDTO.Phone,
            OwnerName = addDTO.OwnerName,
            OwnerPhone = addDTO.OwnerPhone
        };
    }
}
