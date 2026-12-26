// ArgsDemo: reads words typed after "dotnet run --".
Console.WriteLine($"You gave me {args.Length} argument(s).");
if (args.Length > 0)
{
    Console.WriteLine($"The first one is: {args[0]}");
}
