using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using AddisEats.Api.Configuration;
using AddisEats.Api.Models;

using System.Security.Cryptography;


namespace AddisEats.Api.Services.AuthServices;

/// <summary>
/// Responsible for generating JWT access tokens for authenticated users.
/// </summary>
public class AuthService
{
    private readonly JwtOptions _options; //z earlier configuration

    /// <summary>
    /// Initializes the authentication service with JWT configuration settings.
    /// </summary>
    /// <param name="options">
    /// JWT settings loaded from the application's configuration.
    /// </param>
    public AuthService(IOptions<JwtOptions> options)  //IOptions ? // we put JwtOptions in IOptions and then inject it below 
    {
        _options = options.Value;  // we put not on options but rather options.Value - bc we want to use z values (and instead repeatedly writing .value(instead of saying like options.Value.Issuer , we can now say options.Issuer), we put it here)
    }
        //dependency injection

    /// <summary>
    /// Creates a signed JWT access token for the specified user.
    /// </summary>
    /// <param name="user">The authenticated user receiving the token.</param>
    /// <returns>The serialized JWT access token.</returns>
    public string CreateAccessToken(User user)  //creats token //finally returns z token
    {
        //4 variables 

        var claims = new[] //array of claims 
        {
            //4 claims
            //claim : where we put z info about that specific user 
            //u can find 2 things in every claim : 1. JwtRegisteredClaimNames 2. ClaimTypes
            //some are bydefault known(by jwt) claim names (for eg: when token is generated, commonly user id is stored in token,because after he logs in to check who is he , we need the id, for that purpose jwt have built in names, put in lists *refer table for ppt)
            // or u can create ur own claim name


            new Claim(
                JwtRegisteredClaimNames.Sub, //subject - subject of z information
                user.Id.ToString() //key? //everthing? must be converted to string, because token is string
            ),

            new Claim(
                JwtRegisteredClaimNames.Jti, //jwt identifier //not mandatory //if no id(or not unique?), u can send Guid (globally unique id)
                Guid.NewGuid().ToString()
            ),

            new Claim(
                ClaimTypes.Name, //custom claim
                user.FullName   
            ),

            new Claim(
                ClaimTypes.Role,
                user.Role  
            ),
        };
            
            //remeber z big function purpose is creating token - so when creating token what do we need? 1. claims(needded infos), 2. key (since z token will be encoded we need a key, to decode as well. -where is z key? we configured in our configuration(ie. SigningKey))
            //key
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SigningKey)
            //bring z key and encode 
            //GetBytes: most encryption algorithms work not on char level but on byte level (for better security) - so z key is stored and encoded as bytes?
        );
            // 3. credentials - 
        var credentials = new SigningCredentials(
            key, //z one we did, byte level
            SecurityAlgorithms.HmacSha256); // among many encryption algorithms // this one is built in .net

            // 4. prepare our token
        var token = new JwtSecurityToken( //class with 5
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _options.AccessTokenMinutes
            ),
            signingCredentials: credentials // ?
        );
        // this generates token and puts on a var named token 
        // when token is generated it has 3 parts: 1.payloads 2.claims 3.sign [r z names correct?]

        return new JwtSecurityTokenHandler()
            .WriteToken(token); //it takes converts token to string

    }
    // thus we did a token generator function
    

    /// <summary>
    /// Generates a cryptographically secure random refresh token.
    /// </summary>
    public string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    /// <summary>
    /// Creates a SHA-256 hash of a refresh token for secure storage.
    /// </summary>
    public string HashRefreshToken(string refreshToken)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(refreshToken);
        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToBase64String(hashBytes);
    }

}