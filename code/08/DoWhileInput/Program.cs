// DoWhileInput: the ask-until-valid pattern written with do-while.
int age;
bool valid;

do
{
    Console.Write("Your age: ");
    valid = int.TryParse(Console.ReadLine(), out age) && age is >= 0 and <= 120;
    if (!valid)
    {
        Console.WriteLine("Please enter an age from 0 to 120.");
    }
} while (!valid);

Console.WriteLine($"Thanks! In 10 years you'll be {age + 10}.");
