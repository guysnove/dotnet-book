// Conversions: changing a value from one type to another.
int whole = 7;
double asDouble = whole;              // implicit: always safe
Console.WriteLine($"asDouble = {asDouble}");

double price = 3.99;
int truncated = (int)price;           // explicit cast: drops the decimals
Console.WriteLine($"(int)3.99 = {truncated}");
Console.WriteLine($"Math.Round(3.99) = {Math.Round(price)}");

string typed = "42";
int number = int.Parse(typed);        // text -> number
Console.WriteLine($"number + 1 = {number + 1}");
Console.WriteLine($"typed + 1 = {typed + 1}");

string text = number.ToString();      // number -> text
Console.WriteLine($"text has {text.Length} characters");

decimal cost = decimal.Parse("2.50");
Console.WriteLine($"cost * 3 = {cost * 3}");

bool ok = int.TryParse("abc", out int result);
Console.WriteLine($"TryParse(\"abc\"): ok = {ok}, result = {result}");
