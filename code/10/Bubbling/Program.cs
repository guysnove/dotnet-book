// Bubbling: an exception travels up through the methods until something catches it.
try
{
    Console.WriteLine("Main: starting");
    PlaceOrder(-2);
    Console.WriteLine("Main: this line is skipped");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Main: caught '{ex.Message}'");
}
Console.WriteLine("Main: carrying on");

static void PlaceOrder(int quantity)
{
    Console.WriteLine("PlaceOrder: checking");
    try
    {
        CheckQuantity(quantity);
        Console.WriteLine("PlaceOrder: this line is skipped too");
    }
    finally
    {
        Console.WriteLine("PlaceOrder: finally runs on the way out");
    }
}

static void CheckQuantity(int quantity)
{
    Console.WriteLine("CheckQuantity: throwing");
    if (quantity < 1) throw new ArgumentException("Quantity must be at least 1.");
}
