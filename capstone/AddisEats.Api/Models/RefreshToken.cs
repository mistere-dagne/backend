namespace AddisEats.Api.Models;

/// <summary>
/// Represents a refresh token issued to an authenticated user.
/// </summary>
public class RefreshToken
{
    /// <summary>
    /// Gets or sets the unique identifier of the refresh token.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the ID of the user who owns this token.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the securely hashed refresh token.
    /// </summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets when the refresh token was created (UTC).
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets when the refresh token expires (UTC).
    /// </summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>
    /// Gets or sets when the refresh token was revoked (UTC).
    /// Null means it has not been revoked.
    /// </summary>
    public DateTime? RevokedAtUtc { get; set; }

    /// <summary>
    /// Gets or sets the hash of the replacement token after rotation.
    /// </summary>
    public string? ReplacedByTokenHash { get; set; }

    /// <summary>
    /// Indicates whether this token is active and has not expired.
    /// </summary>
    public bool IsActive =>
        RevokedAtUtc == null &&
        DateTime.UtcNow < ExpiresAtUtc;
}
