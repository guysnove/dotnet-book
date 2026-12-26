// PriorityLabel: turning TaskFlow's priority number into a label and a colour.
int priority = 1;
string label = priority switch
{
    1 => "High",
    2 => "Medium",
    3 => "Low",
    _ => "Unknown"
};
string colour = label switch
{
    "High" => "red",
    "Medium" => "orange",
    _ => "grey"
};
Console.WriteLine($"Priority {priority}: {label} (shown in {colour})");

int score = 7;
string nested = score > 8 ? "great" : score > 5 ? "good" : "keep going";
Console.WriteLine($"Nested ?: gives \"{nested}\" - correct, but hard to read");
