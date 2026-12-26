// MenuSwitch: choosing by exact value with a switch statement.
Console.WriteLine("1) New order  2) Show menu  3) Opening hours  0) Quit");
Console.Write("Choose: ");
string choice = Console.ReadLine() ?? "";

switch (choice)
{
    case "1":
        Console.WriteLine("Starting a new order...");
        break;
    case "2":
        Console.WriteLine("Coffee 2.20 | Cake 3.75 | Tea 1.80");
        break;
    case "3":
        Console.WriteLine("Open every day, 08:00-19:00");
        break;
    case "0":
    case "q":
        Console.WriteLine("Goodbye!");
        break;
    default:
        Console.WriteLine($"Unknown option: {choice}");
        break;
}
