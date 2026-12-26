using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the information required to register a new user.
/// </summary>
public class RegisterDTO
{
    /// <summary>
    /// Gets or sets the user's full name.
    /// </summary>
    [Required]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's Ethiopian mobile number.
    /// </summary>
    [Required]
    [RegularExpression(@"^09\d{8}$",
        ErrorMessage = "Enter a valid Ethiopian mobile number.")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's password.
    /// </summary>
    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}