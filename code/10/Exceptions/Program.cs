// Exceptions: catching problems you can't prevent, and cleaning up.
string[] inputs = { "4", "zero", "0" };

foreach (string text in inputs)
{
    try
    {
        int people = int.Parse(text);
        decimal share = 24.00m / people;
        Console.WriteLine($"{text}: each pays {share:F2}");
    }
    catch (FormatException)
    {
        Console.WriteLine($"{text}: that's not a number");
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine($"{text}: can't split a bill between zero people");
    }
    finally
    {
        Console.WriteLine("  (finished trying)");
    }
}
