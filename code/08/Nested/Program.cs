// Nested: a loop inside a loop draws a grid.
for (int row = 1; row <= 5; row++)
{
    for (int col = 1; col <= 5; col++)
    {
        Console.Write($"{row * col,4}");
    }
    Console.WriteLine();
}

Console.WriteLine();
for (int row = 1; row <= 4; row++)
{
    for (int star = 1; star <= row; star++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
