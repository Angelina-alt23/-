namespace StoreSystem.Models;

public class Payment : Entity
{
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod Method { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }
}
