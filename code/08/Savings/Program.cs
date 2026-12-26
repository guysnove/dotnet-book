// Savings: Practice B - a savings table with compound interest.
decimal balance = 1000.00m;
const decimal Rate = 0.03m;

Console.WriteLine("Year   Interest     Balance");
for (int year = 1; year <= 5; year++)
{
    decimal interest = Math.Round(balance * Rate, 2);
    balance += interest;
    Console.WriteLine($"{year,4} {interest,10:F2} {balance,11:F2}");
}

int years = 0;
decimal goal = 1000.00m;
while (goal < 2000.00m)
{
    goal += Math.Round(goal * Rate, 2);
    years++;
}
Console.WriteLine($"At 3% a year, EUR 1000 doubles in {years} years.");
