using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.OrderServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        o.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        o.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

    builder.Services.Configure<ApiBehaviorOptions>(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var problemDetails = new ValidationProblemDetails(
                context.ModelState
            )
            {
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest
            };

            problemDetails.Extensions["code"] = "VALIDATION_FAILED";

            problemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

            return new BadRequestObjectResult(problemDetails);
        };
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRestaurantService, RestaurantService>(); //service registration
builder.Services.AddScoped<IMenuItemService, MenuItemService>();
builder.Services.AddScoped<IOrderService, OrderService>();
//adding CORS config (cross origin resource sharing) - used in frontend integration?
builder.Services.AddCors(options => 
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:3000")  //we can also say (*) -to say accept anything not a specific port
            .AllowAnyHeader()
            .AllowAnyMethod())
            //we can alo add using ,  for accepting multiple ports
            );

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

/* think of middleware like - security guard / airport procedure ; 
- is a component that inspects requests and passes ; 
- one middleware must finish before continuing to other middleware runs  *ORDER MATTERS 
- also the response goes through the same path (but on reverse)
- lets do our own middleware 
on program.cs
*/
// Demonstration: Inline middleware : defined directly in Program.cs
// vs convention-based middleware: requires a separate class

// lets create custom inline middleware
// 1 
app.Use( //when doing/adding custom middleware , - but rare case bc we mostly use pre-configured ones
    async (context, next) => //commonly middleware needs 2 things/parameters: context & next , .net bydefault gives u ?
    /*
    - context: data or info about the request, by default in dotnet?
    - request delegate(next): after z middleware finishes its own work , for whom it gives the que to? (*where we decide) ; useing built in class called request delegate? 
    */
{
    // Runs when the HTTP request enters this middleware.
    Console.WriteLine("The request is coming in.");

    // then passes execution to the next middleware and waits for it to complete
    await next(context);
    // from here it immediately goes to the next middleware , ie. * it jumps anything after next ! - thus used as a divider?

    // This runs during reverse , and then also jumps anything after next 
    Console.WriteLine("The request is still going out.");
});
// 2nd middlware (for clearer demo)
app.Use(async (context, next) =>
{
    Console.WriteLine("The request is still coming in.");

    await next(context);

    Console.WriteLine("The request is going out.");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors("frontend"); //ie policy name = frontend

app.MapControllers();

app.Run();
