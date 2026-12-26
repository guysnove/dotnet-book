// IntroduceFriend: Practice B (one possible answer).
// Usage:  dotnet run -- Sam "playing guitar"
if (args.Length < 2)
{
    Console.WriteLine("Please give a name and a hobby, for example:");
    Console.WriteLine("  dotnet run -- Sam \"playing guitar\"");
}
else
{
    string friend = args[0];
    string hobby = args[1];
    Console.WriteLine($"Everyone, meet {friend}!");
    Console.WriteLine($"{friend} loves {hobby}.");
    Console.WriteLine($"Ask {friend} about {hobby} - you'll be there for hours.");
}
