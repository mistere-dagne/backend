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

    /// <summary>
    /// Gets or sets the refresh token used to obtain a new access token.
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the refresh-token expiration time in UTC.
    /// </summary>
    public DateTime RefreshTokenExpiresAtUtc { get; set; }
}


