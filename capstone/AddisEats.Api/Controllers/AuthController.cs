using AddisEats.Api.DTOs;
using AddisEats.Api.Services.UserServices; //for demo user 
using AddisEats.Api.Services.AuthServices; //token generater 
using Microsoft.AspNetCore.Identity; // for password hasher for verifiying
using Microsoft.AspNetCore.Mvc; // bc controller
using AddisEats.Api.Models;
using AddisEats.Api.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace AddisEats.Api.Controllers;

/// <summary>
/// Handles authentication-related HTTP requests, including user login.
/// </summary>
/// <remarks>
/// This controller currently uses demo users stored in memory.
/// Database-backed user authentication will be implemented later.
/// </remarks>
[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly DemoUserService _demoUserService;  // why? when loggin in(user sends phone and password) , to use check by phone (bc we dont have user name)
    private readonly IPasswordHasher<User> _hasher;  // after finiding by phone , we check z password using verifyhasher //takes user object so i injected that too
    private readonly AuthService _authService;  //if z login is perfect - token is generated and return to frontend , that is done by auth service

    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Initializes the authentication controller with the services
    /// required to find users, verify passwords, and generate access tokens.
    /// </summary>
    /// <param name="demoUserService">Service used to find demo users by phone number.</param>
    /// <param name="hasher">Service used to verify hashed passwords.</param>
    /// <param name="authService">Service responsible for generating JWT access tokens.</param>
    /// <param name="jwtOptions">JWT configuration options.</param>
    /// <param name="logger">Logger used to record authentication events.</param>
    public AuthController(
        DemoUserService demoUserService,
        IPasswordHasher<User> hasher,
        AuthService authService,
        IOptions<JwtOptions> jwtOptions,
        ILogger<AuthController> logger
    )
    {
       _demoUserService = demoUserService; 
       _hasher = hasher;
       _authService = authService;
       _jwtOptions = jwtOptions.Value;
       _logger = logger;
    } 
    //dependency injection

    /// <summary>
    /// Authenticates a user using their phone number and password,
    /// then generates a JWT access token when the credentials are valid.
    /// </summary>
    /// <param name="request">The login request containing the user's phone number and password.</param>
    /// <returns>
    /// A login response containing the access token, token type, and expiration time
    /// when authentication succeeds; otherwise, an unauthorized or validation response.
    /// </returns>
    /// <response code="200">The user was authenticated successfully.</response>
    /// <response code="400">The login request contains invalid or missing information.</response>
    /// <response code="401">The supplied credentials are invalid.</response>
    [HttpPost("login")]     // 1 endpoint
    [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDTO> Login(LoginDTO request)   //we can also use IActionResult (what was their difference?*)
    {
        var user = _demoUserService.FindByPhone(request.Phone);

        if (user is null)
        {
            _logger.LogWarning("Login attempt failed.");

            return Unauthorized(
                new
                {
                    message = "Invalid phone number or password."
                }
            );
        }

        // if z phone passes
        var result = _hasher.VerifyHashedPassword(  // *
            user,
            user.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login attempt failed.");

            return Unauthorized(
                new
                {
                    message = "Invalid phone number or password."
                }
            );
        }

        // if success
        var accessToken = _authService.CreateAccessToken(user);   //token generated

        _logger.LogInformation(
            "User {UserId} logged in successfully.",
            user.Id
        );

        var response = new LoginResponseDTO
        {
            AccessToken = accessToken,
            TokenType = "Bearer", //not mandatory to write here
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(
                _jwtOptions.AccessTokenMinutes
            )
        };  //give response to user

        return Ok(response); //200
    }

    // thus we prepared a login endpoint (for our demo user ??)
}


