// StringMethods: searching and changing text.
string email = "  Ana.Learner@Example.com ";

string clean = email.Trim().ToLower();
Console.WriteLine($"[{clean}]");
Console.WriteLine($"Length: {clean.Length}");
Console.WriteLine($"Contains '@'? {clean.Contains('@')}");

int at = clean.IndexOf('@');
Console.WriteLine($"'@' is at position {at}");
Console.WriteLine($"User: {clean.Substring(0, at)}");
Console.WriteLine($"Domain: {clean.Substring(at + 1)}");
Console.WriteLine(clean.Replace(".", " dot "));
