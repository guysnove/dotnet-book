// CloseEnough: comparing doubles safely.
double d = 0.1 + 0.2;
Console.WriteLine(d == 0.3);
Console.WriteLine(Math.Abs(d - 0.3) < 0.000001);
