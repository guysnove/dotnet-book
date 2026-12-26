// FindPair: break leaves only the innermost loop.
int target = 10;
bool found = false;

for (int x = 1; x <= 9 && !found; x++)
{
    for (int y = x + 1; y <= 9; y++)
    {
        Console.WriteLine($"  trying {x} x {y}");
        if (x * y == target)
        {
            Console.WriteLine($"Found: {x} x {y} = {target}");
            found = true;
            break;
        }
    }
}
