// ConditionalBreak: 100 orders, and one of them is wrong.
decimal[] orders = new decimal[100];
for (int i = 0; i < orders.Length; i++)
{
    orders[i] = 5.00m + i % 7;
}
orders[72] = -50.00m;

decimal total = 0m;
for (int i = 0; i < orders.Length; i++)
{
    total += orders[i];
}
Console.WriteLine($"Day total: {total:F2}");
