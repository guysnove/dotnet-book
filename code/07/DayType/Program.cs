// DayType: several values sharing one result in a switch expression.
foreach (string day in new[] { "Mon", "Sat", "Sun", "Xyz" })
{
    string type = day switch
    {
        "Sat" or "Sun" => "weekend",
        "Mon" or "Tue" or "Wed" or "Thu" or "Fri" => "weekday",
        _ => "unknown"
    };
    Console.WriteLine($"{day}: {type}");
}
