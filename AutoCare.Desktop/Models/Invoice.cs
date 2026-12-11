using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoCare.Desktop.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty; // e.g., INV-2026-001

    public int ServiceOrderId { get; set; }
    public ServiceOrder ServiceOrder { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PartsTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LaborTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GrandTotal { get; set; }

    [Required, MaxLength(20)]
    public string PaymentStatus { get; set; } = "Unpaid"; // Unpaid, Partial, Paid

    public DateTime IssuedDate { get; set; } = DateTime.Now;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}