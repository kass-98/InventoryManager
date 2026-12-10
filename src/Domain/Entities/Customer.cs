using Domain.Common;

namespace Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty; // RFC

    // Navegación: un cliente tiene muchas ventas
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
