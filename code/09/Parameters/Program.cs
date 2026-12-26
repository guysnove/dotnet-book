// Parameters: giving a method the information it needs.
Greet("Ana");
Greet("Ben");
PrintLine('*', 20);
PrintLine('-', 10);

static void Greet(string name)
{
    Console.WriteLine($"Welcome to Sunny Cafe, {name}!");
}

static void PrintLine(char symbol, int length)
{
    Console.WriteLine(new string(symbol, length));
}
