// Compare: comparison and logical operators give bool values.
int age = 17;
decimal balance = 12.50m;

Console.WriteLine($"age >= 18: {age >= 18}");
Console.WriteLine($"age == 17: {age == 17}");
Console.WriteLine($"age != 17: {age != 17}");
Console.WriteLine($"balance < 20: {balance < 20}");

bool isAdult = age >= 18;
bool hasMoney = balance > 10;
Console.WriteLine($"isAdult && hasMoney: {isAdult && hasMoney}");
Console.WriteLine($"isAdult || hasMoney: {isAdult || hasMoney}");
Console.WriteLine($"!isAdult: {!isAdult}");

Console.WriteLine($"\"Tea\" == \"tea\": {"Tea" == "tea"}");
