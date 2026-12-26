// TicketPrice: a switch expression with relational patterns.
Console.Write("Age: ");
int age = int.Parse(Console.ReadLine() ?? "0");

decimal price = age switch
{
    < 0 => throw new ArgumentException("Age can't be negative"),
    < 4 => 0.00m,
    < 13 => 4.50m,
    >= 65 => 5.00m,
    _ => 9.00m
};

string label = price == 0 ? "free" : $"EUR {price:F2}";
Console.WriteLine($"Ticket: {label}");
