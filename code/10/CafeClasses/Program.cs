// CafeClasses: Sunny Cafe's till, built from classes in separate files.
using CafeClasses.Models;

Menu menu = new Menu();
menu.Add(new MenuItem("Coffee", 2.20m));
menu.Add(new MenuItem("Cake", 3.75m));
menu.Add(new MenuItem("Tea", 1.80m));

Order order = new Order(1);
string[] requests = { "coffee", "cake", "Coffee", "muffin" };
int[] quantities = { 2, 1, 1, 1 };

for (int i = 0; i < requests.Length; i++)
{
    if (menu.TryFind(requests[i], out MenuItem? item))
    {
        order.Add(item!, quantities[i]);
    }
    else
    {
        Console.WriteLine($"Not on the menu: {requests[i]}");
    }
}

Console.WriteLine(order.Receipt());

try
{
    order.Add(new MenuItem("Tea", 1.80m), 0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}
