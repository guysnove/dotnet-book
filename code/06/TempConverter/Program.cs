// TempConverter: Celsius to Fahrenheit (Exercise 1).
Console.Write("Temperature in Celsius: ");
double celsius = double.Parse(Console.ReadLine() ?? "0");

double fahrenheit = celsius * 9 / 5 + 32;

Console.WriteLine($"{celsius} C = {fahrenheit:F1} F");
