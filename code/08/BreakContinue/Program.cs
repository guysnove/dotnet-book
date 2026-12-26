// BreakContinue: skipping and stopping inside a loop.
for (int table = 1; table <= 10; table++)
{
    if (table == 4)
    {
        Console.WriteLine($"Table {table}: reserved, skipping");
        continue;
    }
    if (table == 7)
    {
        Console.WriteLine($"Table {table}: free! Stopping the search.");
        break;
    }
    Console.WriteLine($"Table {table}: occupied");
}
Console.WriteLine("Search finished.");
