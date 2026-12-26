// The same order total as JsTotal, in C# (decimal is exact for money)
var prices = new Dictionary<string, decimal>
{
    ["coffee"] = 2.20m, ["tea"] = 1.80m, ["large"] = 0.50m, ["oatMilk"] = 0.30m
};
string[] order = ["coffee", "large", "oatMilk"];
int quantity = 3;

decimal total = 0;
foreach (string part in order)
{
    total += prices[part];
}
total *= quantity;
Console.WriteLine($"Total: €{total:F2}");
