using System.ComponentModel.DataAnnotations;

namespace FormsLab.Models;

// A bigger order: a customer, and several lines.
public class BigOrder
{
    public Customer Customer { get; set; } = new();
    public List<OrderLine> Lines { get; set; } = new();
}

public class Customer
{
    [Required] public string? Name { get; set; }
    public string? Phone { get; set; }
}

public class OrderLine
{
    [Required] public string? Drink { get; set; }
    [Range(1, 10)] public int Quantity { get; set; } = 1;
}

// For the [Bind] experiment: a class with a property no visitor should set.
public class Account
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsAdmin { get; set; }
}

// A search form sent with GET: its values arrive in the query string.
public class MenuFilter
{
    [Range(0.5, 20, ErrorMessage = "Choose a price between €0.50 and €20.")]
    public decimal? MaxPrice { get; set; }
    public bool VegetarianOnly { get; set; }
}
