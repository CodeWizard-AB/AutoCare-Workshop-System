using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoCare.Desktop.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Role { get; set; } = "Receptionist"; // Admin, Manager, Receptionist, Mechanic

    [MaxLength(20)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties (EF Core relationships)
    public ICollection<ServiceOrder> AssignedOrders { get; set; } = new List<ServiceOrder>();
    public ICollection<Payment> ReceivedPayments { get; set; } = new List<Payment>();
}