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
}
