using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mappers;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices; //to inject z service here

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
    private readonly IMenuItemService _menuItemService; //add a dependency
    private readonly ILogger<OrderService> _logger;  // for logging information about order-related events
    //  private readonly ILogger<T> _logger; -> common syntax, -> T - thee who writes z log, -> ILogger = built-in
    
    public OrderService(IRestaurantService restaurantService,
       IMenuItemService menuItemService,
       ILogger<OrderService> logger // dependency injection to allow OrderService to write log messages
       )
    {
        _restaurantService = restaurantService;
        _menuItemService = menuItemService;  
        _logger = logger;
    }
    //now since we dependency injected we can use z GetById method by: _restaurantService.GetById - in ccreate order function


    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(o => o.Id == id);
    }
   
    public Result<Order> CreateOrder(CreateOrderDTO createDTO)
    {
        _logger.LogInformation( // LogInformation = the log level / label
            "Placing order for restaurant {RestaurantId} in {DeliveryAddress}", // Named placeholders allow us to store and search each value separately. // vs concatenation, interpolation
            createDTO.RestaurantId,
            createDTO.DeliveryAddress   // must pass values in the same order as the placeholders
        );
        
        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        
        if (restaurant is null)
        {
            _logger.LogInformation(
                "Order rejected: restaurant {RestaurantId} was not found",
                createDTO.RestaurantId
            );

            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selected restaurant doesn't exist", 404);
        }
        
        if (!restaurant.IsActive)
        {
             _logger.LogInformation(
                "Order rejected: restaurant {RestaurantId} is not active",
                createDTO.RestaurantId
            );

            return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "The selected restaurant is not active", 409);
        }      //we sent to fail (in both) - so then fail takes z data, prepares error, and then return a result

        //now we add 2 more buisness rules regarding menu items
        var menuItem = _menuItemService.GetById(createDTO.MenuItemId);

        if (menuItem is null)
        {
             _logger.LogInformation(
                "Order rejected: menu item {MenuItemId} was not found",
                createDTO.MenuItemId
            );

            return Result<Order>.Fail(
                "MENU_ITEM_NOT_FOUND",
                "The selected menu item does not exist.",
                404
            );
        }

        if (menuItem.RestaurantId != createDTO.RestaurantId)
        {
            _logger.LogInformation(
                "Order rejected: menu item {MenuItemId} does not belong to restaurant {RestaurantId}",
                createDTO.MenuItemId,
                createDTO.RestaurantId
            );

            return Result<Order>.Fail(
                "MENU_ITEM_MISMATCH",
                "The selected menu item does not belong to this restaurant.",
                422
            );
        }

        var order = createDTO.ToOrder(); //bc mapper already transfers the request fields into the Order model.
        
        order.TotalAmount = menuItem.PriceWithVat * createDTO.Quantity;

        order.Id = _nextId++;

        _orders.Add(order);

        // Log the successful business event after the order has been added.
        _logger.LogInformation(
            "Order {OrderId} placed for restaurant {RestaurantId} in {DeliveryAddress}",
            order.Id,
            createDTO.RestaurantId,
            createDTO.DeliveryAddress
        );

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