// BoxDraw: a box of any size, drawn with nested loops.
int width = 8;
int height = 4;

for (int row = 1; row <= height; row++)
{
    for (int col = 1; col <= width; col++)
    {
        bool edge = row == 1 || row == height || col == 1 || col == width;
        Console.Write(edge ? "#" : " ");
    }
    Console.WriteLine();
}
