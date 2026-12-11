using System.Linq;
using AutoCare.Desktop.Data;
using AutoCare.Desktop.Models;

namespace AutoCare.Desktop.Services;

public static class AuthService
{
    // Holds the active user session across all screens (like React AuthContext)
    public static User? CurrentUser { get; private set; }

    public static bool Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        using var db = new AppDbContext();
        var hashed = DbSeeder.HashPassword(password.Trim());

        var user = db.Users.FirstOrDefault(u =>
            u.Username == username.Trim().ToLower() &&
            u.PasswordHash == hashed &&
            u.IsActive);

        if (user == null)
            return false;

        CurrentUser = user;
        return true;
    }

    public static void Logout()
    {
        CurrentUser = null;
    }

    // Helper checks for Role-Based Access Control (RBAC)
    public static bool IsAdmin => CurrentUser?.Role == "Admin";
    public static bool IsManagerOrAdmin => CurrentUser?.Role is "Admin" or "Manager";
    public static bool CanManageBilling => CurrentUser?.Role is "Admin" or "Manager" or "Receptionist";
    public static bool CanUpdateRepairs => CurrentUser?.Role is "Admin" or "Manager" or "Mechanic";
}