// Ternary: a one-line if/else that produces a value.
int items = 1;
Console.WriteLine($"You have {items} {(items == 1 ? "item" : "items")}.");
items = 3;
Console.WriteLine($"You have {items} {(items == 1 ? "item" : "items")}.");

int temperature = 31;
string advice = temperature > 25 ? "Iced coffee weather!" : "Hot coffee weather!";
Console.WriteLine(advice);
