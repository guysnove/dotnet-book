// ReadIntMethod: the ask-until-valid loop, written once and reused.
int coffees = ReadInt("How many coffees? ", 0, 20);
int cakes = ReadInt("How many cakes? ", 0, 20);
int table = ReadInt("Table number? ", 1, 12);

Console.WriteLine($"Table {table}: {coffees} coffee(s), {cakes} cake(s)");

static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
        {
            return value;
        }
        Console.WriteLine($"  Please enter a whole number from {min} to {max}.");
    }
}
