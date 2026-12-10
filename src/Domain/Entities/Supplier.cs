using Domain.Common;

namespace Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Navegación: un proveedor tiene muchos productos
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
