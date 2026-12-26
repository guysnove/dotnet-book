// TimesGrid: a full times table with a header row.
const int Size = 6;

Console.Write("   |");
for (int col = 1; col <= Size; col++) { Console.Write($"{col,4}"); }
Console.WriteLine();
Console.WriteLine(new string('-', 4 + Size * 4));

for (int row = 1; row <= Size; row++)
{
    Console.Write($"{row,2} |");
    for (int col = 1; col <= Size; col++)
    {
        Console.Write($"{row * col,4}");
    }
    Console.WriteLine();
}
