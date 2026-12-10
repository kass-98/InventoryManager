using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Sale : BaseEntity
{
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public SaleStatus Status { get; set; } = SaleStatus.Pending;
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }

    // Navegación: una venta tiene muchos renglones (SaleItem) y una factura (1 a 1)
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public Invoice? Invoice { get; set; }
}
