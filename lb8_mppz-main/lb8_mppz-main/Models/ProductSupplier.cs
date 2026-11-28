namespace StoreSystem.Models;

public class ProductSupplier : Entity
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}
