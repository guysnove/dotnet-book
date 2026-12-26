// OrdersPerCustomer: a Dictionary whose values are Lists.
Dictionary<string, List<decimal>> orders = new Dictionary<string, List<decimal>>();

AddOrder(orders, "Ana", 8.15m);
AddOrder(orders, "Ben", 5.40m);
AddOrder(orders, "Ana", 12.50m);
AddOrder(orders, "Ana", 2.20m);

foreach (KeyValuePair<string, List<decimal>> customer in orders)
{
    List<decimal> list = customer.Value;
    Console.WriteLine($"{customer.Key}: {list.Count} order(s), total {list.Sum():F2}  [{string.Join(", ", list)}]");
}

static void AddOrder(Dictionary<string, List<decimal>> orders, string name, decimal amount)
{
    if (!orders.ContainsKey(name))
    {
        orders[name] = new List<decimal>();
    }
    orders[name].Add(amount);
}
