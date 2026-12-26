// Every letter is stored as a number. Let's ask the computer to show us.
string word = "Hi";
foreach (char letter in word)
{
    int code = letter;
    string bits = Convert.ToString(code, 2).PadLeft(8, '0');
    Console.WriteLine($"{letter} -> {code} -> {bits}");
}
