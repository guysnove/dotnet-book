namespace UiLab.Models;

public class Address
{
    public string? Street { get; set; }
    public string? Town { get; set; }
}

// An order with two addresses: one partial, used twice with for="…".
public class Delivery
{
    public string? Name { get; set; }
    public Address Home { get; set; } = new();
    public Address Work { get; set; } = new();
}

public class Cake
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public DateOnly BakedOn { get; set; }
}
