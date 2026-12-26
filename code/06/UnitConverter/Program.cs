// UnitConverter: Practice A.
const double KmPerMile = 1.609344;

Console.Write("Distance in kilometres: ");
double km = double.Parse(Console.ReadLine() ?? "0");

double miles = km / KmPerMile;
double metres = km * 1000;

Console.WriteLine($"{km} km = {miles:F2} miles = {metres:N0} metres");
