// OptionalNamed: default values for parameters, and naming arguments.
PrintReceiptLine("Coffee", 2.20m);
PrintReceiptLine("Cake", 3.75m, quantity: 2);
PrintReceiptLine(price: 1.80m, item: "Tea", quantity: 3);

static void PrintReceiptLine(string item, decimal price, int quantity = 1)
{
    Console.WriteLine($"{item,-8} {quantity,2} x {price,5:F2} = {quantity * price,6:F2}");
}
