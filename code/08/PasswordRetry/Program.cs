// PasswordRetry: Practice A - three attempts, then locked.
const string Saved = "Sunny2026";
const int MaxAttempts = 3;
bool success = false;

for (int attempt = 1; attempt <= MaxAttempts; attempt++)
{
    Console.Write($"Password (attempt {attempt} of {MaxAttempts}): ");
    if ((Console.ReadLine() ?? "") == Saved)
    {
        success = true;
        break;
    }
    Console.WriteLine("Wrong password.");
}

Console.WriteLine(success ? "Welcome!" : "Too many attempts. Account locked for 15 minutes.");
