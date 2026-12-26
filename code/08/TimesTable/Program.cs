// TimesTable: a for loop counts for you.
Console.Write("Which times table? ");
int n = int.Parse(Console.ReadLine() ?? "1");

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{i,2} x {n} = {i * n,3}");
}
