using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]  // naming rules
public class OrderController : ControllerBase
{
    // dependency injection
    private readonly IOrderService _orderService;
    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    //since we had 2 methods we'll cerate 2 endpts
    [HttpGet("{id:int}")]

    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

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

    [HttpPost()] //the data it takes is object*
    
    // for 201 - Order successfully created
    [ProducesResponseType(  // an ASP.NET Core attribute used to document the possible responses of an endpoint.
        typeof(Order),  // specifies the response body type
        StatusCodes.Status201Created)]  //corresponding HTTP status code
    // 400 = Submitted data failed validation.
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]   // ValidationProblemDetails contains the validation errors.
    // 404 = Requested restaurant was not found.
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    // 409 = Business rule conflic
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    // thus we cn add any cases we think of 
    // These attributes provide metadata that Swagger/OpenAPI uses o document the endpoint's expected responses

    /* 
    We use different documentation mechanisms to describe an API.
    Although they work together in Swagger/OpenAPI, they serve different purposes:

    1. [ProducesResponseType] — STRUCTURED API METADATA
    It tells API documentation tools and clients WHAT responses
    the endpoint can produce.
    Written above controller actions and displayed in Swagger under
    the endpoint's Responses section (status codes and schemas).

    2. XML documentation comments (///) — HUMAN-READABLE EXPLANATIONS
    Describe what an endpoint does, what its parameters mean,
    and the meaning of its possible responses.
    Help developers UNDERSTAND the endpoint and HOW to use it.
    Written above endpoints, parameters, and DTO properties.
    Generated into an XML file and displayed in Swagger as descriptions.

    Both contribute to the same Swagger/OpenAPI documentation,
    but serve different purposes.
    */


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
    
    [HttpPatch("{id:int}/status")]

    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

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