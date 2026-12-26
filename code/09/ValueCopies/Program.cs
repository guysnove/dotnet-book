// ValueCopies: a method gets a copy of a number, not the original.
int cups = 3;
AddOne(cups);
Console.WriteLine($"After AddOne(cups): cups = {cups}");

cups = AddOneAndReturn(cups);
Console.WriteLine($"After cups = AddOneAndReturn(cups): cups = {cups}");

static void AddOne(int n)
{
    n++;
    Console.WriteLine($"  inside AddOne: n = {n}");
}

static int AddOneAndReturn(int n)
{
    return n + 1;
}
