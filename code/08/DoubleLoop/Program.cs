// DoubleLoop: why you shouldn't stop a loop with == on doubles.
double x = 0.0;
int safety = 0;

while (x != 1.0 && safety < 15)
{
    x += 0.1;
    safety++;
    Console.WriteLine($"x = {x}");
}
Console.WriteLine(safety == 15 ? "Stopped by the safety limit: x never equalled 1.0" : "Reached 1.0");
