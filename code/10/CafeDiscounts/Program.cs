// CafeDiscounts: the case study extended with an IDiscount interface.
using CafeDiscounts.Models;

Menu menu = new Menu();
menu.Add(new MenuItem("Coffee", 2.20m));
menu.Add(new MenuItem("Cake", 3.75m));
menu.Add(new MenuItem("Tea", 1.80m));

Order first = new Order(1);
first.Add(Find("coffee"), 3);
first.Add(Find("cake"), 1);
Console.WriteLine(first.Receipt());
Console.WriteLine();

Order second = new Order(2);
second.Add(Find("tea"), 2);
second.Add(Find("cake"), 2);
second.Discount = new PercentDiscount("Staff 10%", 10);
Console.WriteLine(second.Receipt());

MenuItem Find(string name) =>
    menu.TryFind(name, out MenuItem? item) ? item! : throw new ArgumentException($"Not on the menu: {name}");
