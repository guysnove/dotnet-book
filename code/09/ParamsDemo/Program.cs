// ParamsDemo: passing a collection, or any number of values, to a method.
int[] scores = { 7, 8, 8 };
Console.WriteLine($"Total of an array: {Total(scores)}");
Console.WriteLine($"Total of three values: {Total(1, 2, 3)}");
Console.WriteLine($"Total of nothing: {Total()}");

static int Total(params int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers) sum += n;
    return sum;
}
