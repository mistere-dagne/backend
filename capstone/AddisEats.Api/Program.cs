using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.OrderServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Middleware;

using System.Reflection;          // Access information about the application assembly.
using System.IO;                  // Provides file and directory path utilities.
using Microsoft.OpenApi.Models;   // Provides OpenAPI documentation models.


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

    // Customize the automatic response returned when model validation fails.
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

// Register Swagger/OpenAPI services. //Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    // Configure Swagger to include API information and XML documentation.
    options =>
    {
        // Add basic information about our API.
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Addis Eats API",
            Version = "v1",
            Description = "Ordering and delivery API for restaurants in Addis Ababa."
        });

        // Get the name of the currently executing assembly and its XML file.
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

        // Combine the application's base directory with the XML filename / get z full patj
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

        // Tell Swagger to read our XML documentation comments.
        options.IncludeXmlComments(xmlPath);
    });

// Register application services using scoped 
builder.Services.AddScoped<IRestaurantService, RestaurantService>(); //service registration
builder.Services.AddScoped<IMenuItemService, MenuItemService>();
builder.Services.AddScoped<IOrderService, OrderService>();
// Configure the CORS policy for the frontend
builder.Services.AddCors(options => 
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:3000")  //we can also say (*) -to say accept anything not a specific port
            .AllowAnyHeader()
            .AllowAnyMethod())
            //we can alo add using ,  for accepting multiple ports
            );

var app = builder.Build();

// Custom conventional middleware.
// Order matters!
// requests enter from top to bottom; VS responses unwind from bottom to top
app.UseMiddleware<ExceptionHandlingMiddleware>();   // Handles unhandled exceptions
app.UseMiddleware<CorrelationIdMiddleware>();   // Identifies each request
app.UseMiddleware<RequestTimingMiddleware>();   // Logs request duration and status

/* think of middleware like - security guard / airport procedure ; 
- is a component that inspects requests and passes ; 
- one middleware must finish before continuing to other middleware runs  *ORDER MATTERS 
- also the response goes through the same path (but on reverse)
- lets do our own middleware 
on program.cs
*/

// Demonstration: Inline middleware : defined directly in Program.cs
// vs convention-based middleware: requires a separate class

// 1st inline middleware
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
if (app.Environment.IsDevelopment())    // Enable Swagger only in the Development environment
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();  // Redirect HTTP requests to HTTP

app.UseRouting();   // Match incoming requests to their endpoints.

app.UseCors("frontend");    // Apply the configured CORS policy

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();   // Map controller endpoints

app.Run();