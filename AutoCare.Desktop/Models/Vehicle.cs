using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoCare.Desktop.Models;

public class Vehicle
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    [Required, MaxLength(30)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Make { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    [MaxLength(30)]
    public string? Color { get; set; }

    public int CurrentMileage { get; set; }

    public ICollection<ServiceOrder> ServiceOrders { get; set; } = new List<ServiceOrder>();
}