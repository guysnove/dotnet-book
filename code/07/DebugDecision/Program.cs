// DebugDecision: why didn't the discount apply? Print the conditions.
decimal subtotal = 20.00m;
bool isMember = false;
const decimal BigOrderLimit = 20.00m;

Console.WriteLine($"isMember = {isMember}");
Console.WriteLine($"subtotal > BigOrderLimit = {subtotal > BigOrderLimit}");
Console.WriteLine($"subtotal >= BigOrderLimit = {subtotal >= BigOrderLimit}");

if (isMember || subtotal > BigOrderLimit)
{
    Console.WriteLine("Discount applied");
}
else
{
    Console.WriteLine("No discount");
}
