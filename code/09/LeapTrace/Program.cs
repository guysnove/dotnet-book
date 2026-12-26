foreach (int year in new[] { 1900, 2000, 2024, 2026 })
{
    Console.WriteLine($"{year}: {IsLeapYear(year)}");
}

static bool IsLeapYear(int year)
{
    if (year % 400 == 0) return true;
    if (year % 100 == 0) return false;
    return year % 4 == 0;
}
