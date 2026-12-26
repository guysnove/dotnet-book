namespace CafeDiscounts.Models;

public class OrderLine
{
    public MenuItem Item { get; }
    public int Quantity { get; private set; }
    public decimal LineTotal => Item.Price * Quantity;

    public OrderLine(MenuItem item, int quantity)
    {
        Item = item;
        Quantity = quantity;
    }

    public void AddMore(int quantity) => Quantity += quantity;
}
