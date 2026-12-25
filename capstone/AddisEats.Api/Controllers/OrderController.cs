using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]  // naming rules
[Authorize] // all endpoints require an authenticated user
public class OrderController : ControllerBase
{
    // dependency injection
    private readonly IOrderService _orderService;
    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Retrieves an order using its ID.
    /// </summary>
    /// <param name="id">The ID of the order to retrieve.</param>
    /// <response code="200">The requested order was found.</response>
    /// <response code="404">No order was found with the specified ID.</response>
   
    [HttpGet("{id:int}")]

    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]

    public IActionResult GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "about:blank",
                Title = "Order not found",
                Status = 404,
                Detail = $"Order with ID {id} was not found.",
                Extensions = { 
                        ["code"] = "ORDER_NOT_FOUND",
                        ["traceId"] = HttpContext.TraceIdentifier
                          }
            });
        }
        return Ok(order);
    }

        // XML documentation comments
    /// <summary>
    /// Places a new order for delivery.
    /// </summary>
    /// <param name="createDTO">
    /// Contains the restaurant, menu item, customer, and delivery information.
    /// </param>
    /// <response code="201">
    /// The order was successfully created.
    /// </response>
    /// <response code="400">
    /// The submitted request contains invalid data.
    /// </response>
    /// <response code="404">
    /// The requested restaurant or menu item was not found.
    /// </response>
    /// <response code="409">
    /// The order could not be placed because of a business rule conflict.
    /// </response>
    /// <response code="422">
    /// The selected menu item does not belong to the specified restaurant.
    /// </response>
    
    [HttpPost()] //the data it takes is object*
    
    // for 201 - Order successfully created
    [ProducesResponseType(  // an ASP.NET Core attribute used to document the possible responses of an endpoint.
        typeof(Order),  // specifies the response body type
        StatusCodes.Status201Created)]  //corresponding HTTP status code
    // 400 = Submitted data failed validation.
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]   // ValidationProblemDetails contains the validation errors.
    // 404 = Requested restaurant was not found.
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    // 409 = Business rule conflict
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    // thus we cn add any cases we think of 
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    // These attributes provide metadata that Swagger/OpenAPI uses o document the endpoint's expected responses
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]


    public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)  //annotation=FromBody*: bc we get z data from json body //commonly used for POST, PUT
    {        
        //var order = _orderService.CreateOrder(createDTO);
        var result = _orderService.CreateOrder(createDTO);
        
        if(!result.IsSuccess)
        {
            var problemDetails = new ProblemDetails
            {
                Title = result.Error!.Message,
                Status = result.Error.Status
            };

            problemDetails.Extensions["code"] = result.Error.Code; // bc .net 8 dont support >5 parameters?

            problemDetails.Extensions["traceId"] = HttpContext.TraceIdentifier;

            return new ObjectResult(problemDetails)
            {
                StatusCode = result.Error.Status
            };
        }

        var order = result.Value!; // ie the new o passed //!  : tells the compiler that Value is not null when IsSuccess is true.

        return CreatedAtAction(
            nameof(GetById), 
            new {id = order.Id },
            order
            );
        //we instead say can say: return Ok(order) - but rembr we need to send perfect status code and ok=200 but for created = 201 -so  better use z new function above!
    }
    //see our post method takes createorderDTO as parameter - what fields? - lets do put validations
    
    /// <summary>
    /// Updates the status of an existing order.
    /// </summary>
    /// <param name="id">The ID of the order to update.</param>
    /// <param name="updateDTO">Contains the new order status.</param>
    /// <response code="200">The order status was successfully updated.</response>
    /// <response code="400">The submitted request contains invalid data.</response>
    /// <response code="404">No order was found with the specified ID.</response>
   
    [HttpPatch("{id:int}/status")]

    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult UpdateStatus(int id, [FromBody] OrderStatusDTO updateDTO)
    {
        var updated = _orderService.UpdateStatus(id, updateDTO.Status);

        if (!updated)
        {
            return NotFound(new ProblemDetails
        {
            Type = "about:blank",
            Title = "Order not found",
            Status = 404,
            Detail = $"Order with ID {id} was not found.",
            Extensions = { ["code"] = "ORDER_NOT_FOUND",
                            ["traceId"] = HttpContext.TraceIdentifier }
        });
        }

        return Ok(_orderService.GetById(id));
    } 
}