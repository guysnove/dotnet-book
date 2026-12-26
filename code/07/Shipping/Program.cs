// Shipping: Practice A.
Console.Write("Parcel weight in kg: ");
if (!decimal.TryParse(Console.ReadLine(), out decimal kg) || kg <= 0)
{
    Console.WriteLine("Please enter a weight above 0.");
    return;
}

Console.Write("Destination (PT, EU or WORLD): ");
string zone = (Console.ReadLine() ?? "").Trim().ToUpper();

decimal basePrice = zone switch
{
    "PT" => 3.50m,
    "EU" => 8.00m,
    "WORLD" => 15.00m,
    _ => -1m
};

if (basePrice < 0)
{
    Console.WriteLine($"Unknown destination: {zone}");
    return;
}

decimal extra = kg > 2 ? (kg - 2) * 1.20m : 0m;
Console.WriteLine($"Shipping to {zone}: EUR {basePrice + extra:F2}");
