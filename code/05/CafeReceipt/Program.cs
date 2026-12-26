// CafeReceipt: the chapter's case study.
// Asks for a customer's name and drink, then prints a receipt.

Console.WriteLine("Welcome to Sunny Cafe!");
Console.WriteLine();

Console.Write("Your name: ");
string? customer = Console.ReadLine();

Console.Write("Your drink: ");
string? drink = Console.ReadLine();

string today = DateTime.Now.ToString("yyyy-MM-dd");

Console.WriteLine();
Console.WriteLine($"""
    ==============================
            SUNNY CAFE
    ==============================
    Date:      {today}
    Customer:  {customer}
    Drink:     {drink}
    ------------------------------
    Thank you, {customer}! Enjoy.
    ==============================
    """);
