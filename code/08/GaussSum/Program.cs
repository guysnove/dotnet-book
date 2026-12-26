// GaussSum: add up 1 + 2 + ... + 100 with a loop, and check with a formula.
int n = 100;
int sum = 0;
for (int i = 1; i <= n; i++)
{
    sum += i;
}
Console.WriteLine($"Loop:    1 + 2 + ... + {n} = {sum}");
Console.WriteLine($"Formula: {n} x {n + 1} / 2 = {n * (n + 1) / 2}");
