namespace CafeDiscounts.Models;

public class Order
{
    private readonly List<OrderLine> lines = new();

    public int Number { get; }
    public IReadOnlyList<OrderLine> Lines => lines;
    public decimal Subtotal => lines.Sum(l => l.LineTotal);
    public IDiscount Discount { get; set; } = new NoDiscount();
    public decimal Total => Subtotal - Discount.AmountOff(Subtotal);

    public Order(int number)
    {
        Number = number;
    }

    public void Add(MenuItem item, int quantity)
    {
        if (quantity < 1 || quantity > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be from 1 to 20.");
        }

        OrderLine? existing = lines.FirstOrDefault(l => l.Item == item);
        if (existing is not null)
        {
            existing.AddMore(quantity);
        }
        else
        {
            lines.Add(new OrderLine(item, quantity));
        }
    }

    public string Receipt()
    {
        var text = new System.Text.StringBuilder();
        text.AppendLine($"Order {Number}");
        foreach (OrderLine line in lines)
        {
            text.AppendLine($"  {line.Quantity,2} x {line.Item.Name,-7} {line.LineTotal,7:F2}");
        }
        if (Discount.AmountOff(Subtotal) > 0)
        {
            text.AppendLine($"  Subtotal:    {Subtotal,7:F2}");
            text.AppendLine($"  {Discount.Name,-12} {-Discount.AmountOff(Subtotal),7:F2}");
        }
        text.Append($"  Total:       {Total,7:F2}");
        return text.ToString();
    }
}
