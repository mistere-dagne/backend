using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

/// <summary>
/// Provides an in-memory collection of demo users for authentication exercises.
/// </summary>
/// <remarks>
/// This service is intended for classroom demonstration purposes.
/// Users are not persisted and will be recreated when the application restarts.
/// </remarks>
public class DemoUserService
{
    private readonly List<User> _users = new();

    // Stores refresh-token records in memory.
    private readonly List<RefreshToken> _refreshTokens = new();

    private int _nextRefreshTokenId = 1;

    private readonly IPasswordHasher<User> _passwordHasher;

    /// <summary>
    /// Initializes the demo user service and seeds the initial demo accounts.
    /// </summary>
    /// <param name="passwordHasher">
    /// The password hashing service used to hash demo-user passwords.
    /// </param>
    public DemoUserService(IPasswordHasher<User> passwordHasher)
    {
        _passwordHasher = passwordHasher;

        // Seed demo users when the service is initialized.
        SeedDemoUsers();
    }

    /// <summary>
    /// Creates the three demo accounts required for the authentication exercise:
    /// Customer, Restaurant, and Courier.
    /// </summary>
    private void SeedDemoUsers()
    {
        // Customer demo user
        AddDemoUser(
            1,
            "Almaz Bekele",
            "0911234567",
            "Customer"
        );

        // Restaurant demo user
        AddDemoUser(
            2,
            "Abebe Kebede",
            "0922234567",
            "Restaurant"
        );

        // Courier demo user
        AddDemoUser(
            3,
            "Dawit Tadesse",
            "0973345678",
            "Courier"
        );
    }

    /// <summary>
    /// Creates a demo user, hashes the demo password, and adds the user
    /// to the in-memory collection.
    /// </summary>
    /// <param name="id">The unique identifier assigned to the demo user.</param>
    /// <param name="fullName">The full name of the demo user.</param>
    /// <param name="phone">The Ethiopian mobile number of the demo user.</param>
    /// <param name="role">The role assigned to the demo user.</param>
    private void AddDemoUser(
        int id,
        string fullName,
        string phone,
        string role
    )
    {
        var user = new User
        {
            Id = id,
            FullName = fullName,
            Phone = phone,
            Role = role
        };

        // HashPassword generates a password hash instead of storing the original plaintext password.
        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            "Addis@123"
        );

        // Store the user with the hashed password.
        _users.Add(user);
    }

    /// <summary>
    /// Finds a demo user using their registered phone number.
    /// </summary>
    /// <param name="phone">The phone number used to search for the user.</param>
    /// <returns>
    /// The matching user if found; otherwise, null.
    /// </returns>
    public User? FindByPhone(string phone)
    {
        return _users.FirstOrDefault(
            user => user.Phone == phone
        );
    }

    /// <summary>
    /// Registers a new customer after checking that the phone number is not already used.
    /// </summary>
    /// <param name="fullName">The new user's full name.</param>
    /// <param name="phone">The new user's Ethiopian mobile number.</param>
    /// <param name="password">The new user's plaintext password, which will be hashed before storage.</param>
    /// <returns>The newly registered user, or null if the phone number already exists.</returns>
    public User? RegisterUser(string fullName, string phone, string password)
    {
        if (FindByPhone(phone) != null)
        {
            return null;
        }

        var user = new User
        {
            Id = _users.Max(existingUser => existingUser.Id) + 1,
            FullName = fullName,
            Phone = phone,
            Role = "Customer"
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, password);

        _users.Add(user);

        return user;
    }

    /// <summary>
    /// Finds a demo user using their unique identifier.
    /// </summary>
    /// <param name="userId">The user's unique identifier.</param>
    /// <returns>The matching user, or null if not found.</returns>
    public User? GetUserById(int userId)
    {
        return _users.FirstOrDefault(
            user => user.Id == userId
        );
    }

    /// <summary>
    /// Stores a newly issued refresh-token record in memory.
    /// </summary>
    public void AddRefreshToken(RefreshToken refreshToken)
    {
        refreshToken.Id = _nextRefreshTokenId++;
        _refreshTokens.Add(refreshToken);
    }

    /// <summary>
    /// Finds a refresh-token record using its hashed token value.
    /// </summary>
    public RefreshToken? FindRefreshTokenByHash(string tokenHash)
    {
        return _refreshTokens.FirstOrDefault(
            token => token.TokenHash == tokenHash
        );
    }

    /// <summary>
    /// Revokes a refresh token and optionally records its replacement.
    /// </summary>
    public bool RevokeRefreshToken(
        string tokenHash,
        string? replacedByTokenHash = null)
    {
        var refreshToken = FindRefreshTokenByHash(tokenHash);

        if (refreshToken == null || refreshToken.RevokedAtUtc != null)
        {
            return false;
        }

        refreshToken.RevokedAtUtc = DateTime.UtcNow;
        refreshToken.ReplacedByTokenHash = replacedByTokenHash;

        return true;
    }

    /// <summary>
    /// Retrieves all refresh-token records belonging to a specific user.
    /// </summary>
    public List<RefreshToken> GetRefreshTokensByUserId(int userId)
    {
        return _refreshTokens
            .Where(token => token.UserId == userId)
            .ToList();
    }

    /// <summary>
    /// Revokes all active refresh tokens belonging to a specific user.
    /// </summary>
    public int RevokeAllRefreshTokensForUser(int userId)
    {
        var activeTokens = _refreshTokens.Where(token =>
            token.UserId == userId &&
            token.RevokedAtUtc == null);

        int revokedCount = 0;

        foreach (var token in activeTokens)
        {
            token.RevokedAtUtc = DateTime.UtcNow;
            revokedCount++;
        }

        return revokedCount;
    }

}
