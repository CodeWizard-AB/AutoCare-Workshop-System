using System.Linq;
using System.Security.Cryptography;
using System.Text;
using AutoCare.Desktop.Models;

namespace AutoCare.Desktop.Data;

public static class DbSeeder
{
    public static void SeedDefaultData()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User
                {
                    FullName = "System Administrator",
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"),
                    Role = "Admin",
                    Phone = "01700000001",
                    IsActive = true
                },
                new User
                {
                    FullName = "Workshop Manager",
                    Username = "manager",
                    PasswordHash = HashPassword("manager123"),
                    Role = "Manager",
                    Phone = "01700000002",
                    IsActive = true
                },
                new User
                {
                    FullName = "Front Desk Receptionist",
                    Username = "reception",
                    PasswordHash = HashPassword("reception123"),
                    Role = "Receptionist",
                    Phone = "01700000003",
                    IsActive = true
                },
                new User
                {
                    FullName = "Senior Mechanic",
                    Username = "mechanic",
                    PasswordHash = HashPassword("mechanic123"),
                    Role = "Mechanic",
                    Phone = "01700000004",
                    IsActive = true
                }
            );
            db.SaveChanges();
        }
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}