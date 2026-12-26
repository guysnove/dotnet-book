// PasswordCheck: a worked example combining several checks.
Console.Write("Choose a password: ");
string password = Console.ReadLine() ?? "";

bool longEnough = password.Length >= 12;
bool hasSpace = password.Contains(' ');
bool isCommon = password.Equals("password123456", StringComparison.OrdinalIgnoreCase)
             || password.Equals("123456789012", StringComparison.Ordinal);

string verdict;
if (password.Length == 0)
{
    verdict = "Please type a password.";
}
else if (isCommon)
{
    verdict = "Too common - attackers try this one first.";
}
else if (!longEnough)
{
    int missing = 12 - password.Length;
    verdict = $"Too short: add {missing} more character{(missing == 1 ? "" : "s")}.";
}
else
{
    verdict = hasSpace ? "Strong (a passphrase with spaces - great!)" : "Strong enough.";
}

Console.WriteLine(verdict);
