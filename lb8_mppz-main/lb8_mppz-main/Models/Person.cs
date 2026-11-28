namespace StoreSystem.Models;

public abstract class Person : Entity
{
    public string FullName { get; set; } = string.Empty;

    public abstract string Describe();
}
