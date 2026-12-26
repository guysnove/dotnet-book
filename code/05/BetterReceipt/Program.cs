// BetterReceipt: the chapter challenge (one possible answer).
// Run with:  dotnet run -- "Moon Cafe"   to change the cafe's name.

string cafe = "SUNNY CAFE";
if (args.Length > 0)
{
    cafe = args[0];
}

Console.WriteLine($"Welcome to {cafe}!");
Console.WriteLine();

Console.Write("Your name: ");
string? customer = Console.ReadLine();

Console.Write("Your drink: ");
string? drink = Console.ReadLine();

Console.Write("Size (small, medium, large): ");
string? size = Console.ReadLine();

string today = DateTime.Now.ToString("yyyy-MM-dd");
string time = DateTime.Now.ToString("HH:mm");

Console.WriteLine();
Console.WriteLine($"""
    ==============================
            {cafe}
          Fresh coffee daily
    ==============================
    Date:      {today}  {time}
    Customer:  {customer}
    Drink:     {drink} ({size})
    ------------------------------
    Thank you, {customer}! Enjoy.
    ==============================
    """);
