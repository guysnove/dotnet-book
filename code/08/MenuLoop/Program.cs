// MenuLoop: a do-while loop runs its body at least once.
string choice;

do
{
    Console.WriteLine();
    Console.WriteLine("1) Show menu  2) Opening hours  0) Quit");
    Console.Write("Choose: ");
    choice = (Console.ReadLine() ?? "").Trim();

    switch (choice)
    {
        case "1":
            Console.WriteLine("Coffee 2.20 | Cake 3.75 | Tea 1.80");
            break;
        case "2":
            Console.WriteLine("Every day, 08:00-19:00");
            break;
        case "0":
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine($"Unknown option: {choice}");
            break;
    }
} while (choice != "0");
