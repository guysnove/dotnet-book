// ListPitfalls: you can't change a list while foreach is visiting it.
List<int> quantities = new List<int> { 2, 0, 3, 0, 1 };

for (int i = quantities.Count - 1; i >= 0; i--)
{
    if (quantities[i] == 0) { quantities.RemoveAt(i); }
}
Console.WriteLine($"Without zeros: {string.Join(", ", quantities)}");

foreach (int q in quantities)
{
    if (q == 3) { quantities.Remove(q); }
}
