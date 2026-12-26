// AgeCheck: your first decision with if and else.
Console.Write("How old are you? ");
int age = int.Parse(Console.ReadLine() ?? "0");

if (age >= 18)
{
    Console.WriteLine("You can open an account.");
}
else
{
    Console.WriteLine("Sorry, you must be 18 or older.");
}

Console.WriteLine("Thank you for visiting.");
