namespace StoreSystem.Models;

public class Customer : Person
{
    public string Phone { get; set; } = string.Empty;

    public LoyaltyCard? LoyaltyCard { get; set; }
    public List<Order> Orders { get; set; } = new();

    public override string Describe() => $"Покупець: {FullName}, телефон: {Phone}";
}
