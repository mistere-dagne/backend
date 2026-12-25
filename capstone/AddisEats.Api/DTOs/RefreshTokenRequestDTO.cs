using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents a request to obtain new authentication tokens.
/// </summary>
public class RefreshTokenRequestDTO
{
    /// <summary>
    /// Gets or sets the refresh token supplied by the client.
    /// </summary>
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
