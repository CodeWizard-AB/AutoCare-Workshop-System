using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoCare.Desktop.Models;

public class Customer
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // One customer can own multiple vehicles
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}