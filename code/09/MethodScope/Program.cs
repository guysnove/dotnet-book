// MethodScope: each method has its own variables.
int total = 100;
ShowTotal();
Console.WriteLine($"Main program: total = {total}");

static void ShowTotal()
{
    int total = 5;
    Console.WriteLine($"Inside ShowTotal: total = {total}");
}
