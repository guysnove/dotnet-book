// ChangeMaker: Exercise 4 - change in coins, using / and %.
Console.Write("Change to give, in cents: ");
int cents = int.Parse(Console.ReadLine() ?? "0");

int twoEuro = cents / 200;
cents = cents % 200;
int oneEuro = cents / 100;
cents %= 100;
int fifty = cents / 50;
cents %= 50;
int twenty = cents / 20;
cents %= 20;
int ten = cents / 10;
cents %= 10;

Console.WriteLine($"2 euro: {twoEuro}, 1 euro: {oneEuro}, 50c: {fifty}, 20c: {twenty}, 10c: {ten}, left: {cents}c");
