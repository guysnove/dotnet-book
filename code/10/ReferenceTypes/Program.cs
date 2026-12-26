// ReferenceTypes: two variables can point to the same object.
int x = 5;
int y = x;
y = 99;
Console.WriteLine($"ints:    x = {x}, y = {y}");

Counter first = new Counter();
Counter second = first;
second.Count = 99;
Console.WriteLine($"objects: first.Count = {first.Count}, second.Count = {second.Count}");

AddTen(first);
Console.WriteLine($"after AddTen(first): first.Count = {first.Count}");

Counter third = new Counter { Count = 99 };
Console.WriteLine($"first == second? {first == second}   first == third? {first == third}");

static void AddTen(Counter c) => c.Count += 10;

class Counter
{
    public int Count { get; set; }
}
