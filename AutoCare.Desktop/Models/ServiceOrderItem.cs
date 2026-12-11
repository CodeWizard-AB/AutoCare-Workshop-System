using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoCare.Desktop.Models;

public class ServiceOrderItem
{
    public int Id { get; set; }

    public int ServiceOrderId { get; set; }
    public ServiceOrder ServiceOrder { get; set; } = null!;

    public int? PartId { get; set; } // Null if this row is pure labor
    public SparePart? Part { get; set; }

    [Required, MaxLength(150)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ItemType { get; set; } = "Part"; // Labor or Part

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}