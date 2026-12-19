namespace AddisEats.Api.Models;

/// <summary>
/// Represents a registered user of the Addis Eats application.
/// </summary>
public class User
{
    /// <summary>
    /// Gets or sets the unique identifier of the user.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the full name of the user.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Ethiopian mobile number associated with the user.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hashed password of the user.
    /// The original plaintext password must never be stored.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the role assigned to the user.
    /// Defaults to Customer when a role is not explicitly provided.
    /// </summary>
    public string Role { get; set; } = "Customer";
    // for now anyone login can use everything,  but later we'll restrict based on role    
}
