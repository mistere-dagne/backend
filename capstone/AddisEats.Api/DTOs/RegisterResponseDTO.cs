namespace AddisEats.Api.DTOs;

/// <summary>
/// Represents the public information returned after successful registration.
/// </summary>
public class RegisterResponseDTO
{
    /// <summary>
    /// Gets or sets the registered user's unique identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the registered user's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the registered user's phone number.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the registered user's role.
    /// </summary>
    public string Role { get; set; } = string.Empty;
}