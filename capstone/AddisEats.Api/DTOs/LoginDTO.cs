using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the login credentials submitted by a user.
/// </summary>
public class LoginDTO
{
    /// <summary>
    /// Gets or sets the Ethiopian mobile number submitted by the user.
    /// </summary>
    /// <example>0911234567</example>
    [Required]
    [RegularExpression(
        @"^09\d{8}$|^07\d{8}$",
        ErrorMessage = "Enter a valid Ethiopian mobile number."
    )]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the plaintext password submitted for verification.
    /// This value must never be returned in an API response or written to logs.
    /// </summary>
    /// <example>Addis@123</example>
    [Required]
    public string Password { get; set; } = string.Empty;
}