// Lists: a collection that can grow and shrink.
List<string> orders = new List<string>();
orders.Add("Coffee");
orders.Add("Cake");
orders.Add("Tea");
orders.Add("Coffee");
Console.WriteLine($"{orders.Count} orders: {string.Join(", ", orders)}");

orders.Remove("Cake");
orders.Insert(0, "Juice");
Console.WriteLine($"Now: {string.Join(", ", orders)}");

Console.WriteLine($"Contains Tea? {orders.Contains("Tea")}");
Console.WriteLine($"First Coffee at position {orders.IndexOf("Coffee")}");

orders.Sort();
Console.WriteLine($"Sorted: {string.Join(", ", orders)}");

foreach (string item in orders)
{
    Console.WriteLine($"  - {item}");
}
