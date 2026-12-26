// Login: combining conditions with && and ||, and comparing text.
const string SavedUser = "ana";
const string SavedPassword = "Sunny2026";

Console.Write("Username: ");
string user = (Console.ReadLine() ?? "").Trim();
Console.Write("Password: ");
string password = Console.ReadLine() ?? "";

bool userOk = string.Equals(user, SavedUser, StringComparison.OrdinalIgnoreCase);
bool passwordOk = password == SavedPassword;

if (userOk && passwordOk)
{
    Console.WriteLine($"Welcome back, {user}!");
}
else if (user == "" || password == "")
{
    Console.WriteLine("Please fill in both fields.");
}
else
{
    Console.WriteLine("Wrong username or password.");
}
