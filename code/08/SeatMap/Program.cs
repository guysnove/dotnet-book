// SeatMap: nested loops with letters for rows and numbers for seats.
int taken = 0;
for (char row = 'A'; row <= 'D'; row++)
{
    Console.Write($"{row}  ");
    for (int seat = 1; seat <= 8; seat++)
    {
        bool isTaken = (row + seat) % 3 == 0;
        if (isTaken) { taken++; }
        Console.Write(isTaken ? "[X]" : "[ ]");
    }
    Console.WriteLine();
}
Console.WriteLine($"{taken} of 32 seats taken");
