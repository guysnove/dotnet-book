// Nullable: int? can hold a number, or no value at all.
int? rating = null;
Console.WriteLine($"Has a rating? {rating.HasValue}");
Console.WriteLine($"Rating shown: {rating ?? 0}");

rating = 4;
Console.WriteLine($"Has a rating? {rating.HasValue}");
Console.WriteLine($"Rating shown: {rating ?? 0}");
