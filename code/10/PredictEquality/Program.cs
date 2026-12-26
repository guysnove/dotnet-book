// PredictEquality: classes compare references, records compare values.
ItemClass c1 = new ItemClass("Tea", 1.80m);
ItemClass c2 = new ItemClass("Tea", 1.80m);
ItemRecord r1 = new ItemRecord("Tea", 1.80m);
ItemRecord r2 = new ItemRecord("Tea", 1.80m);

Console.WriteLine(c1 == c2);
Console.WriteLine(r1 == r2);

List<ItemRecord> basket = new List<ItemRecord> { r1 };
Console.WriteLine(basket.Contains(new ItemRecord("Tea", 1.80m)));
ItemRecord r3 = r2 with { Price = 1.90m };
Console.WriteLine(r1 == r3);

class ItemClass
{
    public string Name { get; }
    public decimal Price { get; }
    public ItemClass(string name, decimal price) { Name = name; Price = price; }
}

record ItemRecord(string Name, decimal Price);
