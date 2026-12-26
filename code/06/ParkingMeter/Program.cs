// ParkingMeter: a worked example. Every started hour is charged.
const decimal PricePerHour = 1.50m;
const int FreeMinutes = 10;

Console.Write("Minutes parked: ");
int minutes = int.Parse(Console.ReadLine() ?? "0");

int chargedMinutes = Math.Max(0, minutes - FreeMinutes);
int hours = (chargedMinutes + 59) / 60;
decimal price = hours * PricePerHour;

Console.WriteLine($"Charged time: {chargedMinutes} min -> {hours} h");
Console.WriteLine($"To pay: EUR {price:F2}");
