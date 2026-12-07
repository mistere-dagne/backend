using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mappers;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;

namespace AddisEats.Api.Services.OrderServices;

public class OrderService : IOrderService
{
    //lets first prepare an empty list before implementiong our methods - for temporary memory/RAM
    private static readonly List<Order> _orders = new List<Order>(); //list of orders
    //another var //if error delete 'readonly'
    private static int _nextId = 1; //for id setting
   
    // dependency injection of IRestaurantService 
    //why? ->   what if we create an order on a non existing restaurant?case, we need to check first , thus bring restaurant from IRestaurantService(3 methods , we can use z GetById method to know z existence in our case, so lets reuse it *REUSABILITY) 
    //thus when ever u wnat to use any service interface -> inject it -> since its already registered in programcs u can use it anywhere
    private readonly IRestaurantService _restaurantService;
    public OrderService(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }
    //now since we dependency injected we can use z GetById method by: _restaurantService.GetById - in ccreate order function


    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }
   
    public Result<Order> CreateOrder(CreateOrderDTO createDTO)
    {
        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        
        if (restaurant is null)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selected restaurant is doesn't exist", 404);
        }
        
        if (!restaurant.IsActive)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "The selected restaurant is not active", 409);
        }      //we sent to fail (in both) - so then fail takes z data, prepares error, and then return a result

        var order = createDTO.ToOrder(); //bc mapper already transfers the request fields into the Order model.
        order.Id = _nextId++;

        _orders.Add(order);

        return Result<Order>.Ok(order);   //ye fail bro //for ok case 
    }
    public bool UpdateStatus(int id, OrderStatus status)
    {
        var order = GetById(id);

        if (order == null)
        {
            return false;
        }

        order.Status = status;

        return true;
    }
}