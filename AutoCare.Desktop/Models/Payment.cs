using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoCare.Desktop.Models;

public class Payment
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AmountPaid { get; set; }

    [Required, MaxLength(30)]
    public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, MobileBanking

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    public int ReceivedByUserId { get; set; }
    public User ReceivedByUser { get; set; } = null!;
}