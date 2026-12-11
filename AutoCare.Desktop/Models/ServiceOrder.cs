using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoCare.Desktop.Models;

public class ServiceOrder
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string OrderNumber { get; set; } = string.Empty; // e.g., JOB-2026-001

    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public int? MechanicId { get; set; }
    public User? Mechanic { get; set; }

    [Required, MaxLength(25)]
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Delivered

    [MaxLength(500)]
    public string? CustomerComplaint { get; set; }

    [MaxLength(1000)]
    public string? InspectionNotes { get; set; }

    public int OdometerAtService { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }

    public ICollection<ServiceOrderItem> Items { get; set; } = new List<ServiceOrderItem>();
    public Invoice? Invoice { get; set; }
}