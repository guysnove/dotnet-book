// Types: the most common built-in data types.
int age = 29;
long worldPopulation = 8_100_000_000;
double distanceKm = 12.75;
decimal price = 3.50m;
bool isOpen = true;
char grade = 'A';
string city = "Lisbon";

Console.WriteLine($"int:     {age}");
Console.WriteLine($"long:    {worldPopulation}");
Console.WriteLine($"double:  {distanceKm}");
Console.WriteLine($"decimal: {price}");
Console.WriteLine($"bool:    {isOpen}");
Console.WriteLine($"char:    {grade}");
Console.WriteLine($"string:  {city}");
Console.WriteLine($"int goes from {int.MinValue} to {int.MaxValue}");
