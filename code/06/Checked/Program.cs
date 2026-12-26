// Checked: turning silent overflow into an error.
int big = int.MaxValue;
Console.WriteLine(big + 1);
Console.WriteLine(checked(big + 1));
