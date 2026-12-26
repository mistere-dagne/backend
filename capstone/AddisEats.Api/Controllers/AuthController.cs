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
    /// Registers a new customer account using the supplied information.
    /// </summary>
    /// <param name="request">The registration details supplied by the client.</param>
    /// <response code="201">The user was registered successfully.</response>
    /// <response code="400">The request is invalid or the phone number is already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<RegisterResponseDTO> Register(RegisterDTO request)
    {
        var user = _demoUserService.RegisterUser(
            request.FullName,
            request.Phone,
            request.Password
        );

        if (user == null)
        {
            return BadRequest(new
            {
                message = "This phone number is already registered."
            });
        }

        var response = new RegisterResponseDTO
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.Phone,
            Role = user.Role
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }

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

        // Generate a new refresh token.
        var refreshToken = _authService.GenerateRefreshToken();

        // Hash the refresh token before storing it.
        var refreshTokenHash = _authService.HashRefreshToken(refreshToken);

        // Calculate the refresh-token expiration date.
        var refreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(
            _jwtOptions.RefreshTokenDays
        );

        // Store the hashed refresh token.
        _demoUserService.AddRefreshToken(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = refreshTokenExpiresAtUtc
        });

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
            ),
            RefreshToken = refreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc
        };  //give response to user

        return Ok(response); //200
    }

    // thus we prepared a login endpoint (for our demo user ??)


    /// <summary>
    /// Validates an existing refresh token, revokes it, and issues new authentication tokens.
    /// </summary>
    /// <param name="request">The refresh token supplied by the client.</param>
    /// <returns>A new access token and refresh token.</returns>
    /// <response code="200">New tokens were issued successfully.</response>
    /// <response code="400">The request is invalid.</response>
    /// <response code="401">The refresh token is invalid, expired, or revoked.</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDTO> Refresh(RefreshTokenRequestDTO request)
    {
        // Hash the refresh token received from the client.
        var tokenHash = _authService.HashRefreshToken(request.RefreshToken);

        // Find the stored refresh-token record.
        var storedToken = _demoUserService.FindRefreshTokenByHash(tokenHash);

        if (storedToken == null)
        {
            return Unauthorized(new
            {
                message = "Invalid refresh token."
            });
        }

        // If an already-revoked token is reused, revoke all tokens for that user.
        if (storedToken.RevokedAtUtc != null)
        {
            _demoUserService.RevokeAllRefreshTokensForUser(storedToken.UserId);

            return Unauthorized(new
            {
                message = "Invalid refresh token."
            });
        }

        // Reject expired refresh tokens.
        if (DateTime.UtcNow >= storedToken.ExpiresAtUtc)
        {
            return Unauthorized(new
            {
                message = "Invalid refresh token."
            });
        }

        // Find the user who owns this refresh token.
        var user = _demoUserService.GetUserById(storedToken.UserId);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Invalid refresh token."
            });
        }

        // Generate the replacement refresh token.
        var newRefreshToken = _authService.GenerateRefreshToken();
        var newRefreshTokenHash = _authService.HashRefreshToken(newRefreshToken);

        var now = DateTime.UtcNow;
        var refreshTokenExpiresAtUtc = now.AddDays(_jwtOptions.RefreshTokenDays);

        // Revoke the old token and record its replacement.
        _demoUserService.RevokeRefreshToken(
            tokenHash,
            newRefreshTokenHash
        );

        // Store the replacement token's hash.
        _demoUserService.AddRefreshToken(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshTokenExpiresAtUtc
        });

        // Generate a new access token.
        var accessToken = _authService.CreateAccessToken(user);

        var response = new LoginResponseDTO
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresAtUtc = now.AddMinutes(_jwtOptions.AccessTokenMinutes),
            RefreshToken = newRefreshToken,
            RefreshTokenExpiresAtUtc = refreshTokenExpiresAtUtc
        };

        return Ok(response);
    }


    /// <summary>
    /// Revokes the supplied refresh token and ends the user's refresh session.
    /// </summary>
    /// <param name="request">The refresh token supplied by the client.</param>
    /// <response code="204">The refresh token was revoked successfully.</response>
    /// <response code="401">The refresh token is invalid or already revoked.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Logout(RefreshTokenRequestDTO request)
    {
        // Hash the refresh token received from the client.
        var tokenHash = _authService.HashRefreshToken(request.RefreshToken);

        // Revoke the stored refresh token.
        var revoked = _demoUserService.RevokeRefreshToken(tokenHash);

        if (!revoked)
        {
            return Unauthorized(new
            {
                message = "Invalid refresh token."
            });
        }

        return NoContent();
    }
}


