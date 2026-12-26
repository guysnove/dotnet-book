// BillSplitter: the chapter challenge.
Console.Write("Total bill: ");
decimal bill = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Number of people: ");
int people = int.Parse(Console.ReadLine() ?? "1");

decimal share = Math.Round(bill / people, 2);
decimal difference = bill - share * people;

Console.WriteLine($"Each person pays {share:F2}");
Console.WriteLine($"Rounding difference: {difference:F2}");
