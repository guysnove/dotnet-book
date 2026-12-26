// Rounding: Math.Round has a surprise for halves.
Console.WriteLine(Math.Round(2.4));
Console.WriteLine(Math.Round(2.6));
Console.WriteLine(Math.Round(2.5));
Console.WriteLine(Math.Round(3.5));
Console.WriteLine(Math.Round(2.5, MidpointRounding.AwayFromZero));
Console.WriteLine(Math.Round(2.345m, 2));
Console.WriteLine(Math.Round(2.345m, 2, MidpointRounding.AwayFromZero));
Console.WriteLine(Math.Floor(2.9));
Console.WriteLine(Math.Ceiling(2.1));
