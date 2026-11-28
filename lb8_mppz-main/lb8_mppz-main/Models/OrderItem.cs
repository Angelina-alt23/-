namespace StoreSystem.Models;

public class OrderItem : Entity
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal Total => (Product?.Price ?? 0m) * Quantity;
}
