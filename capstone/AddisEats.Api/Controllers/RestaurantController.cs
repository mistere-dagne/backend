using Microsoft.AspNetCore.Mvc; //always when creating a controller
using AddisEats.Api.Mappers;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.DTOs;
using Microsoft.AspNetCore.Authorization;


namespace AddisEats.Api.Controllers;

[ApiController] //annotation refrencing that this class is controller's
[Route("api/v1/restaurants")] // naming conventions

public class RestaurantController : ControllerBase  //implementation
{
    private readonly IRestaurantService _restaurantService; //service injection?
    private readonly IMenuItemService _menuItemService;
    public RestaurantController(IRestaurantService restaurantService, IMenuItemService menuItemService)  
    {
        _restaurantService = restaurantService;
        _menuItemService = menuItemService; //multiple service 
    } //service dependency injection using a constructor
    
   
    /// <summary>
    /// Retrieves a restaurant using its ID.
    /// </summary>
    /// <param name="id">The ID of the restaurant to retrieve.</param>
    /// <response code="200">The requested restaurant was found.</response>
    /// <response code="404">No restaurant was found with the specified ID.</response>
    [Authorize]
    [HttpGet("{id:int:min(1)}")] //added constraint
    
    [ProducesResponseType(typeof(RestaurantDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetRestaurantById (int id)  //returns anything
    {
        var restaurant= _restaurantService.GetById(id); //calls and put on z var
        
        if (restaurant==null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "about:blank",
                Title = "Restaurant not found",
                Status = 404,
                Detail = $"Restaurant with ID {id} was not found.",
                Extensions = { ["code"] = "RESTAURANT_NOT_FOUND",
                                ["traceId"] = HttpContext.TraceIdentifier }
            }); 
        }
        
        return Ok(restaurant.ToDTO()); //ok wz response body 
    }

    /// <summary>
    /// Retrieves a paginated list of restaurants.
    /// </summary>
    /// <param name="query">Contains the pagination and filtering options.</param>
    /// <response code="200">The restaurant list was successfully retrieved.</response>
    
    [HttpGet()]

    [ProducesResponseType(typeof(PaginatedResultDTO<RestaurantDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]   //invalid query values can trigger it
    public IActionResult GetAllRestaurants([FromQuery] RestaurantQuery query) //queries //default values(incase not sent from frontend)
    {
        var restaurants = _restaurantService.GetAll(query);
        
        // var restaurantDTOs = restaurants.Select(r=>r.ToDTO()).ToList();  //non onger needed bc the service handles that

        return Ok(restaurants); 
    }

    //* when implementation called , the service goes
            
    /// <summary>
    /// Retrieves the menu items belonging to a restaurant.
    /// </summary>
    /// <param name="id">The ID of the restaurant.</param>
    /// <param name="category">Optional category used to filter menu items.</param>
    /// <response code="200">The restaurant's menu items were successfully retrieved.</response>
    /// <response code="404">No restaurant was found with the specified ID.</response>
    
    [HttpGet("{id:int:min(1)}/menu")] //constraint

    [ProducesResponseType(typeof(List<MenuItemDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

    public IActionResult GetMenu(int id, [FromQuery] string? category)
    {
        if (_restaurantService.GetById(id) is null)
        {
            return NotFound( new ProblemDetails
            {
                Type = "about:blank",
                Title = "Restaurant not found",
                Status = 404,
                Detail = $"Restaurant with ID {id} was not found.",
                Extensions = { ["code"] = "RESTAURANT_NOT_FOUND",
                                ["traceId"] = HttpContext.TraceIdentifier }
            }
            );
        }

        var items = _menuItemService.ForRestaurant(id, category)
            .Select(m => m.ToDTO())
            .ToList();

        return Ok(items);
    }

    /// <summary>
    /// Creates a new restaurant.
    /// </summary>
    /// <param name="addDTO">Contains the information required to register a restaurant.</param>
    /// <response code="201">The restaurant was successfully created.</response>
    /// <response code="400">The submitted restaurant information contains invalid data.</response>
    
    [Authorize]
    [HttpPost()]
    
    [ProducesResponseType(typeof(RestaurantDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public IActionResult AddRestaurant([FromBody] AddRestaurantDTO addDTO)  //annotation=FromBody*: bc we get z data from json body //commonly used for POST, PUT
    {        
        var restaurant = _restaurantService.AddRestaurant(addDTO);
        return CreatedAtAction(
            nameof(GetRestaurantById), 
            new {id = restaurant.Id },
            restaurant.ToDTO()
            );
        
    }
}
