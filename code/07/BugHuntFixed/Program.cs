// BugHuntFixed: both bugs fixed.
int age = 65;
decimal price;

if (age >= 65)
{
    price = 5.00m;
}
else if (age > 12)
{
    price = 9.00m;
}
else
{
    price = 4.50m;
}

Console.WriteLine($"Age {age}: EUR {price:F2}");
