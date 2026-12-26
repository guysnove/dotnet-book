// CustomException: your own exception type, for your own kind of problem.
Stock stock = new Stock();
stock.Add("cake", 2);

foreach (int wanted in new[] { 1, 5 })
{
    try
    {
        stock.Take("cake", wanted);
        Console.WriteLine($"Took {wanted} cake. Left: {stock.Count("cake")}");
    }
    catch (OutOfStockException ex)
    {
        Console.WriteLine($"Sorry: {ex.Message} (only {ex.Available} left)");
    }
}

class OutOfStockException : Exception
{
    public int Available { get; }
    public OutOfStockException(string item, int available)
        : base($"not enough {item}") { Available = available; }
}

class Stock
{
    private readonly Dictionary<string, int> counts = new();

    public void Add(string item, int n) => counts[item] = Count(item) + n;

    public int Count(string item) => counts.TryGetValue(item, out int n) ? n : 0;

    public void Take(string item, int n)
    {
        int available = Count(item);
        if (n > available) throw new OutOfStockException(item, available);
        counts[item] = available - n;
    }
}
