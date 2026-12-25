using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.OrderServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Middleware;

using System.Reflection;          // Access information about the application assembly.
using System.IO;                  // Provides file and directory path utilities.
using Microsoft.OpenApi;          // Provides OpenAPI documentation models.

using AddisEats.Api.Configuration;
using AddisEats.Api.Models;
using AddisEats.Api.Services.UserServices;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using System.Text;

using AddisEats.Api.Services.AuthServices;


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

        // for autoriztion button to appear:

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme   //my security definition is called Bearer, and here are z properties
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer", // its not mandatory for z user to write bearrer , this adds it
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token" //(without the 'Bearer' prefix)
        });  // this is our policy/ definition configured

        //then
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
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
builder.Services.Configure<JwtOptions>( //what do u configure
    builder.Configuration.GetSection("Jwt") //what settings u use to configure / values
); 

// Register the built-in password hasher for User objects.
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
// eg if we have 2 sides, ie admin login we add:  <IPasswordHasher<Admin>, PasswordHasher<Admin>>

// Register the demo user service.
builder.Services.AddSingleton<DemoUserService>();

// Register the authentication service responsible for generating JWTs.
builder.Services.AddScoped<AuthService>();


var jwt = builder.Configuration.GetSection("Jwt") // Bring JWT configuration values from appsettings.json
    .Get<JwtOptions>()!; // and map them to the JwtOptions class

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
        //telling z guard/middleware use jwt bearer based token
    )
    .AddJwtBearer(options => // //z actual policy (for what condition should i let it pass or no)
    {
        // Configure the conditions for accepting an incoming JWT
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // 1. Validate the token issuer.
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,

                // 2. Validate the intended audience.
                ValidateAudience = true,
                ValidAudience = jwt.Audience,

                // 3. Validate the token lifetime.
                ValidateLifetime = true,
                // we didnt give value because , the token itself contains ExpiredAt

                // Allow a maximum 30-second clock difference.
                ClockSkew = TimeSpan.FromSeconds(30),

                // 4. Validate the token signature.
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    // we use this key to verify the JWT signature
                    Encoding.UTF8.
                    GetBytes(jwt.
                    SigningKey)
                )
            };
    });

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