// Initials: building a result one character at a time.
string name = "Ana Maria da Silva Learner";
string initials = "";

foreach (char c in name)
{
    if (char.IsUpper(c))
    {
        initials += c;
    }
}

Console.WriteLine($"{name} -> {initials}");
