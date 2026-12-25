namespace AddisEats.Api.Configuration;

/// <summary>
/// Represents the JWT authentication settings loaded from appsettings.json.
/// </summary>
/// <remarks>
/// These settings are used when generating and validating JWT access tokens.
/// Keep the signing key private and replace the classroom key with a secure
/// secret managed outside source control before production deployment.
/// </remarks>
public class JwtOptions
{
    /// <summary>
    /// Gets or sets the issuer that identifies the application issuing the token.
    /// </summary>
    public string Issuer { get; set; } = string.Empty;  // who generated this token? in our case "addis eats backend app 

    /// <summary>
    /// Gets or sets the intended audience allowed to receive the token.
    /// </summary>
    public string Audience { get; set; } = string.Empty;  // who is z token generated for? , ie "addiseats frontend/ client 

    /// <summary>
    /// Gets or sets the secret key used to sign and validate JWTs.
    /// This is an HMAC signing key, not an encryption/decryption key.
    /// </summary>
    public string SigningKey { get; set; } = string.Empty;  // critical* , when z token is generated , what is the key we encoded in / encoding key*

    /// <summary>
    /// Gets or sets the access token lifetime in minutes.
    /// </summary>
    public int AccessTokenMinutes { get; set; } = 15;

    /// <summary>
    /// Gets or sets the refresh-token lifetime in days.
    /// </summary>
    public int RefreshTokenDays { get; set; } = 14;
}
