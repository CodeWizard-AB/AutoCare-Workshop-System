using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;

namespace AutoCare.Desktop.Services;

public static class AuthService
{
    public static User? CurrentUser { get; private set; }

    public static (bool Success, string Message) Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "Please enter both username and password.");

        using var db = new AppDbContext();
        var cleanUsername = username.Trim().ToLower();
        var hashed = DbSeeder.HashPassword(password.Trim());

        var user = db.Users.FirstOrDefault(u => u.Username == cleanUsername);

        if (user == null || user.PasswordHash != hashed)
            return (false, "Invalid username or password.");

        if (!user.IsActive)
            return (false, "Your account is pending Super Admin approval. Please contact the Administrator.");

        CurrentUser = user;
        return (true, $"Welcome, {user.FullName}!");
    }

    public static (bool Success, string Message) RegisterUser(
        string fullName, string username, string password, string confirmPassword, string role, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return (false, "Full Name, Username, and Password are required.");

        if (password.Trim().Length < 6)
            return (false, "Password must be at least 6 characters long.");

        if (password != confirmPassword)
            return (false, "Password and Confirm Password do not match.");

        var cleanUsername = username.Trim().ToLower();
        if (cleanUsername.Contains(' '))
            return (false, "Username cannot contain spaces.");

        // Prevent self-registering directly as Admin for security
        var safeRole = role is "Manager" or "Receptionist" or "Mechanic" ? role : "Mechanic";

        using var db = new AppDbContext();

        if (db.Users.Any(u => u.Username == cleanUsername))
            return (false, $"Username '{cleanUsername}' is already taken.");

        var newUser = new User
        {
            FullName = fullName.Trim(),
            Username = cleanUsername,
            PasswordHash = DbSeeder.HashPassword(password.Trim()),
            Role = safeRole,
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            IsActive = false // Locked until Super Admin approves!
        };

        db.Users.Add(newUser);
        db.SaveChanges();

        return (true, "Registration submitted! Please wait for the Super Admin to approve your account.");
    }

    public static void Logout()
    {
        CurrentUser = null;
    }

    public static bool IsAdmin => CurrentUser?.Role == "Admin";
    public static bool IsManagerOrAdmin => CurrentUser?.Role is "Admin" or "Manager";
    public static bool CanManageBilling => CurrentUser?.Role is "Admin" or "Manager" or "Receptionist";
    public static bool CanUpdateRepairs => CurrentUser?.Role is "Admin" or "Manager" or "Mechanic";
}