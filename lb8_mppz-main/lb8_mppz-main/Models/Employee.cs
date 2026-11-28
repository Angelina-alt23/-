namespace StoreSystem.Models;

public class Employee : Person
{
    public string Position { get; set; } = string.Empty;

    public List<Order> Orders { get; set; } = new();

    public override string Describe() => $"Співробітник: {FullName} ({Position})";
}
