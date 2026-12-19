namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the response returned after successful user authentication.
/// </summary>
public class LoginResponseDTO
{
    /// <summary>
    /// Gets or sets the JWT access token issued to the authenticated user.
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the authentication scheme used by the access token.
    /// </summary>
    /// <example>Bearer</example>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Gets or sets the UTC date and time when the access token expires.
    /// </summary>
    /// <example>2026-12-19T15:30:00Z</example>
    public DateTime ExpiresAtUtc { get; set; }
}

    /*
     TIME ZONES AND TOKEN EXPIRATION:
     - Backend servers and databases commonly use UTC (Coordinated Universal Time)
        to store and manage dates consistently, regardless of the user's location.
     - The frontend can convert UTC dates into the user's local time zone when
        displaying information. For example, UTC+3 for Ethiopia.
     - Access tokens have a limited lifetime. For example, a token might expire
     after 15 minutes, 8 hours, or 24 hours, depending on the application's
     security requirements.
     - ExpiresAtUtc tells the frontend when the token is expected to expire.
      The frontend may use this information to clear the locally stored token
      or redirect the user to log in again.
     - However, frontend expiration handling is not sufficient for security.
      The backend independently validates the token's expiration on incoming
      requests through JWT authentication middleware.
     - Therefore, even if the frontend forgets to remove an expired token,
      the backend must reject it.
     */

